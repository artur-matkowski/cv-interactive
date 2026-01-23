using CvInteractive.Core.Tools;

namespace CvInteractive.Infrastructure.LlmProviders;

public interface ILlmProvider
{
    string Name { get; }
    IAsyncEnumerable<LlmStreamChunk> StreamChatAsync(
        IReadOnlyList<LlmMessage> messages,
        IReadOnlyList<ILlmTool> tools,
        CancellationToken cancellationToken = default);
}

public record LlmMessage(string Role, string Content);

public record LlmStreamChunk
{
    public string? Text { get; init; }
    public LlmToolCall? ToolCall { get; init; }
    public bool IsComplete { get; init; }
}

public record LlmToolCall(string ToolName, string Arguments);
