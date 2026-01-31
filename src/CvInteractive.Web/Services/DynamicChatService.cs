using System.Diagnostics;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using CvInteractive.Web.Data.Entities;
using Microsoft.Extensions.Options;

namespace CvInteractive.Web.Services;

/// <summary>
/// Chat service that uses dynamic configuration from the database
/// and tracks usage statistics.
/// </summary>
public class DynamicChatService : IChatService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILlmConfigService _configService;
    private readonly ILlmUsageService _usageService;
    private readonly IDocumentStorageService _documentStorage;
    private readonly ChatSettings _envSettings;
    private readonly ILogger<DynamicChatService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public DynamicChatService(
        IHttpClientFactory httpClientFactory,
        ILlmConfigService configService,
        ILlmUsageService usageService,
        IDocumentStorageService documentStorage,
        IOptions<ChatSettings> envSettings,
        ILogger<DynamicChatService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _configService = configService;
        _usageService = usageService;
        _documentStorage = documentStorage;
        _envSettings = envSettings.Value;
        _logger = logger;
    }

    public IAsyncEnumerable<string> SendMessageStreamingAsync(
        IReadOnlyList<ChatMessage> messages,
        ChatConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        // Default implementation without tracking
        return SendMessageStreamingAsync(messages, configuration, new ChatCallerContext { UseDynamicConfig = false }, cancellationToken);
    }

    public async IAsyncEnumerable<string> SendMessageStreamingAsync(
        IReadOnlyList<ChatMessage> messages,
        ChatConfiguration configuration,
        ChatCallerContext context,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var usageRecord = new LlmUsageRecord
        {
            Slug = context.Slug,
            CreatedAt = DateTime.UtcNow
        };

        ChatSettings effectiveSettings;
        ChatConfiguration effectiveConfig;

        try
        {
            // Get dynamic configuration if requested
            if (context.UseDynamicConfig)
            {
                effectiveSettings = await _configService.GetEffectiveChatSettingsAsync(cancellationToken);

                var dbConfig = await _configService.GetConfigurationAsync(cancellationToken);
                var globalDocs = await _documentStorage.GetAllDocumentsAsContextAsync(cancellationToken);

                // Use passed-in system prompt if provided, fall back to db config
                var systemPrompt = !string.IsNullOrWhiteSpace(configuration.SystemPrompt)
                    ? configuration.SystemPrompt
                    : dbConfig.SystemPrompt;

                effectiveConfig = new ChatConfiguration
                {
                    SystemPrompt = systemPrompt,
                    ContextDocuments = CombineContextDocuments(globalDocs, configuration.ContextDocuments),
                    MaxTokens = configuration.MaxTokens > 0 ? configuration.MaxTokens : dbConfig.DefaultMaxTokens,
                    Temperature = configuration.Temperature > 0 ? configuration.Temperature : dbConfig.DefaultTemperature
                };

                _logger.LogDebug(
                    "Using dynamic config. Endpoint: {Endpoint}, Model: {Model}",
                    effectiveSettings.Endpoint, effectiveSettings.Model);
            }
            else
            {
                effectiveSettings = _envSettings;
                effectiveConfig = configuration;
            }

            usageRecord.Model = effectiveSettings.Model;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load dynamic configuration");
            throw new ChatServiceException("Failed to load configuration", ex);
        }

        // Estimate input tokens (rough approximation: ~4 chars per token)
        var inputText = string.Join(" ", messages.Select(m => m.Content));
        usageRecord.TokensIn = inputText.Length / 4;

        _logger.LogDebug(
            "LLM request starting. Model: {Model}, MessageCount: {MessageCount}, EstimatedTokensIn: {TokensIn}",
            effectiveSettings.Model,
            messages.Count,
            usageRecord.TokensIn);

        var httpClient = CreateHttpClient(effectiveSettings);
        var apiMessages = BuildApiMessages(messages, effectiveConfig);

        var request = new OpenAiChatRequest
        {
            Model = effectiveSettings.Model,
            Messages = apiMessages,
            MaxTokens = effectiveConfig.MaxTokens,
            Temperature = effectiveConfig.Temperature,
            Stream = true
        };

        var json = JsonSerializer.Serialize(request, JsonOptions);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response;
        try
        {
            response = await httpClient.PostAsync("chat/completions", content, cancellationToken);
        }
        catch (TaskCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogDebug("LLM request cancelled by user");
            stopwatch.Stop();
            usageRecord.DurationMs = (int)stopwatch.ElapsedMilliseconds;
            usageRecord.Success = false;
            usageRecord.ErrorMessage = "Cancelled by user";
            await RecordUsageSafe(usageRecord);
            yield break;
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "LLM request timed out after {TimeoutSeconds}s", effectiveSettings.TimeoutSeconds);
            stopwatch.Stop();
            usageRecord.DurationMs = (int)stopwatch.ElapsedMilliseconds;
            usageRecord.Success = false;
            usageRecord.ErrorMessage = "Request timed out";
            await RecordUsageSafe(usageRecord);
            throw new ChatServiceException("Request timed out. Please try again.", ex);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "LLM request failed: {Message}", ex.Message);
            stopwatch.Stop();
            usageRecord.DurationMs = (int)stopwatch.ElapsedMilliseconds;
            usageRecord.Success = false;
            usageRecord.ErrorMessage = $"Connection failed: {ex.Message}";
            await RecordUsageSafe(usageRecord);
            throw new ChatServiceException("Failed to connect to LLM provider.", ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError(
                "LLM API error. Status: {StatusCode}, Body: {ErrorBody}",
                response.StatusCode,
                errorBody);
            stopwatch.Stop();
            usageRecord.DurationMs = (int)stopwatch.ElapsedMilliseconds;
            usageRecord.Success = false;
            usageRecord.ErrorMessage = $"API error: {response.StatusCode}";
            await RecordUsageSafe(usageRecord);
            throw new ChatServiceException($"LLM provider returned error: {response.StatusCode}");
        }

        var outputBuilder = new StringBuilder();
        var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);

        while (!reader.EndOfStream && !cancellationToken.IsCancellationRequested)
        {
            var line = await reader.ReadLineAsync(cancellationToken);

            if (string.IsNullOrEmpty(line))
                continue;

            if (!line.StartsWith("data: "))
                continue;

            var data = line[6..];

            if (data == "[DONE]")
                break;

            OpenAiStreamChunk? chunk;
            try
            {
                chunk = JsonSerializer.Deserialize<OpenAiStreamChunk>(data, JsonOptions);
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Failed to parse SSE chunk: {Data}", data);
                continue;
            }

            var delta = chunk?.Choices?.FirstOrDefault()?.Delta?.Content;
            if (!string.IsNullOrEmpty(delta))
            {
                outputBuilder.Append(delta);
                yield return delta;
            }
        }

        stopwatch.Stop();

        // Estimate output tokens
        usageRecord.TokensOut = outputBuilder.Length / 4;
        usageRecord.DurationMs = (int)stopwatch.ElapsedMilliseconds;
        usageRecord.Success = true;

        _logger.LogDebug(
            "LLM response complete. TokensIn: {TokensIn}, TokensOut: {TokensOut}, DurationMs: {Duration}",
            usageRecord.TokensIn,
            usageRecord.TokensOut,
            usageRecord.DurationMs);

        await RecordUsageSafe(usageRecord);
    }

    private HttpClient CreateHttpClient(ChatSettings settings)
    {
        var client = _httpClientFactory.CreateClient("LlmApi");
        client.BaseAddress = new Uri(settings.Endpoint.TrimEnd('/') + "/");
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", settings.ApiKey);
        client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
        return client;
    }

    private static string CombineContextDocuments(string globalDocs, string sessionDocs)
    {
        if (string.IsNullOrWhiteSpace(globalDocs) && string.IsNullOrWhiteSpace(sessionDocs))
            return string.Empty;

        if (string.IsNullOrWhiteSpace(globalDocs))
            return sessionDocs;

        if (string.IsNullOrWhiteSpace(sessionDocs))
            return globalDocs;

        return $"{globalDocs}\n\n{sessionDocs}";
    }

    private List<OpenAiMessage> BuildApiMessages(
        IReadOnlyList<ChatMessage> messages,
        ChatConfiguration configuration)
    {
        var apiMessages = new List<OpenAiMessage>();

        // Build system message from prompt and context
        var systemContent = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(configuration.SystemPrompt))
        {
            systemContent.AppendLine(configuration.SystemPrompt);
        }

        if (!string.IsNullOrWhiteSpace(configuration.ContextDocuments))
        {
            if (systemContent.Length > 0)
                systemContent.AppendLine();

            systemContent.AppendLine("## Context Documents");
            systemContent.AppendLine(configuration.ContextDocuments);
        }

        if (systemContent.Length > 0)
        {
            apiMessages.Add(new OpenAiMessage
            {
                Role = "system",
                Content = systemContent.ToString()
            });
        }

        // Add conversation messages
        foreach (var message in messages)
        {
            if (message.Role == ChatRole.System)
                continue; // Already handled above

            apiMessages.Add(new OpenAiMessage
            {
                Role = message.Role switch
                {
                    ChatRole.User => "user",
                    ChatRole.Assistant => "assistant",
                    _ => "user"
                },
                Content = message.Content
            });
        }

        return apiMessages;
    }

    private async Task RecordUsageSafe(LlmUsageRecord record)
    {
        try
        {
            await _usageService.RecordUsageAsync(record);
        }
        catch (Exception ex)
        {
            // Don't fail the request if usage recording fails
            _logger.LogWarning(ex, "Failed to record usage for request");
        }
    }

    #region API DTOs

    private class OpenAiChatRequest
    {
        public string Model { get; set; } = string.Empty;
        public List<OpenAiMessage> Messages { get; set; } = [];
        public int MaxTokens { get; set; }
        public double Temperature { get; set; }
        public bool Stream { get; set; }
    }

    private class OpenAiMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    private class OpenAiStreamChunk
    {
        public List<OpenAiChoice>? Choices { get; set; }
    }

    private class OpenAiChoice
    {
        public OpenAiDelta? Delta { get; set; }
    }

    private class OpenAiDelta
    {
        public string? Content { get; set; }
    }

    #endregion
}
