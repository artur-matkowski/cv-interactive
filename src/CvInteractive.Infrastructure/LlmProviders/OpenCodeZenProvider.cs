using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using CvInteractive.Core.Tools;

namespace CvInteractive.Infrastructure.LlmProviders;

public class OpenCodeZenProvider : ILlmProvider
{
    private readonly HttpClient _httpClient;
    private readonly string _model;

    public string Name => "OpenCodeZen";

    public OpenCodeZenProvider(string apiKey, string model = "gpt-4o", string? baseUrl = null)
    {
        _model = model;
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl ?? "https://api.openai.com/v1/")
        };
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
    }

    public async IAsyncEnumerable<LlmStreamChunk> StreamChatAsync(
        IReadOnlyList<LlmMessage> messages,
        IReadOnlyList<ILlmTool> tools,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var requestBody = new
        {
            model = _model,
            messages = messages.Select(m => new { role = m.Role, content = m.Content }).ToArray(),
            tools = tools.Select(t => new
            {
                type = "function",
                function = new
                {
                    name = t.Name,
                    description = t.Description,
                    parameters = JsonSerializer.Deserialize<object>(t.ParametersSchema.RootElement.GetRawText())
                }
            }).ToArray(),
            stream = true
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var request = new HttpRequestMessage(HttpMethod.Post, "chat/completions")
        {
            Content = content
        };

        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);

        var toolName = "";
        var toolArguments = new StringBuilder();

        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync(cancellationToken);
            if (string.IsNullOrEmpty(line) || !line.StartsWith("data: "))
                continue;

            var data = line[6..];
            if (data == "[DONE]")
            {
                if (!string.IsNullOrEmpty(toolName))
                {
                    yield return new LlmStreamChunk
                    {
                        ToolCall = new LlmToolCall(toolName, toolArguments.ToString()),
                        IsComplete = true
                    };
                }
                else
                {
                    yield return new LlmStreamChunk { IsComplete = true };
                }
                yield break;
            }

            var chunk = ParseChunk(data, ref toolName, toolArguments);
            if (chunk != null)
            {
                yield return chunk;
            }
        }
    }

    private static LlmStreamChunk? ParseChunk(string data, ref string toolName, StringBuilder toolArguments)
    {
        try
        {
            using var doc = JsonDocument.Parse(data);
            var delta = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("delta");

            if (delta.TryGetProperty("content", out var contentElement) &&
                contentElement.ValueKind == JsonValueKind.String)
            {
                var text = contentElement.GetString();
                if (!string.IsNullOrEmpty(text))
                {
                    return new LlmStreamChunk { Text = text };
                }
            }

            if (delta.TryGetProperty("tool_calls", out var toolCallsElement))
            {
                foreach (var toolCall in toolCallsElement.EnumerateArray())
                {
                    if (toolCall.TryGetProperty("function", out var function))
                    {
                        if (function.TryGetProperty("name", out var nameElement))
                        {
                            toolName = nameElement.GetString() ?? "";
                        }
                        if (function.TryGetProperty("arguments", out var argsElement))
                        {
                            toolArguments.Append(argsElement.GetString());
                        }
                    }
                }
            }
        }
        catch (JsonException)
        {
        }

        return null;
    }
}
