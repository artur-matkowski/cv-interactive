using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace CvInteractive.Web.Services;

/// <summary>
/// Chat service implementation using OpenAI-compatible API.
/// </summary>
public class OpenAiChatService : IChatService
{
    private readonly HttpClient _httpClient;
    private readonly ChatSettings _settings;
    private readonly ILogger<OpenAiChatService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public OpenAiChatService(
        HttpClient httpClient,
        IOptions<ChatSettings> settings,
        ILogger<OpenAiChatService> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _logger = logger;

        _httpClient.BaseAddress = new Uri(_settings.Endpoint.TrimEnd('/') + "/");
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _settings.ApiKey);
        _httpClient.Timeout = TimeSpan.FromSeconds(_settings.TimeoutSeconds);
    }

    public IAsyncEnumerable<string> SendMessageStreamingAsync(
        IReadOnlyList<ChatMessage> messages,
        ChatConfiguration configuration,
        ChatCallerContext context,
        CancellationToken cancellationToken = default)
    {
        // This basic implementation ignores context - use DynamicChatService for full functionality
        return SendMessageStreamingAsync(messages, configuration, cancellationToken);
    }

    public async IAsyncEnumerable<string> SendMessageStreamingAsync(
        IReadOnlyList<ChatMessage> messages,
        ChatConfiguration configuration,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogDebug(
            "LLM request starting. Model: {Model}, MessageCount: {MessageCount}, MaxTokens: {MaxTokens}",
            _settings.Model,
            messages.Count,
            configuration.MaxTokens);

        var apiMessages = BuildApiMessages(messages, configuration);

        var request = new OpenAiChatRequest
        {
            Model = _settings.Model,
            Messages = apiMessages,
            MaxTokens = configuration.MaxTokens,
            Temperature = configuration.Temperature,
            Stream = true
        };

        var json = JsonSerializer.Serialize(request, JsonOptions);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.PostAsync(
                "chat/completions",
                content,
                cancellationToken);
        }
        catch (TaskCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogDebug("LLM request cancelled by user");
            yield break;
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "LLM request timed out after {TimeoutSeconds}s", _settings.TimeoutSeconds);
            throw new ChatServiceException("Request timed out. Please try again.", ex);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "LLM request failed: {Message}", ex.Message);
            throw new ChatServiceException("Failed to connect to LLM provider.", ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError(
                "LLM API error. Status: {StatusCode}, Body: {ErrorBody}",
                response.StatusCode,
                errorBody);
            throw new ChatServiceException($"LLM provider returned error: {response.StatusCode}");
        }

        var totalTokens = 0;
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
                totalTokens++;
                yield return delta;
            }
        }

        _logger.LogDebug(
            "LLM response complete. ApproxTokensStreamed: {TokenCount}",
            totalTokens);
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

/// <summary>
/// Exception thrown when chat service operations fail.
/// </summary>
public class ChatServiceException : Exception
{
    public ChatServiceException(string message) : base(message) { }
    public ChatServiceException(string message, Exception innerException) : base(message, innerException) { }
}
