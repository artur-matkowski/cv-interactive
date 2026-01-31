namespace CvInteractive.Web.Services;

/// <summary>
/// Orchestrates chat interactions with demo control capabilities.
/// Wraps the chat service to parse actions and coordinate timing.
/// </summary>
public interface IChatOrchestrator
{
    /// <summary>
    /// Processes a chat request, yielding text chunks and action commands.
    /// </summary>
    IAsyncEnumerable<OrchestratedChunk> ProcessStreamAsync(
        IReadOnlyList<ChatMessage> messages,
        OrchestratorContext context,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Context for the chat orchestrator including project and demo state.
/// </summary>
public record OrchestratorContext(
    int? ProjectId,
    string? Slug,
    DemoState? DemoState = null);

/// <summary>
/// A chunk from the orchestrated chat stream.
/// </summary>
public record OrchestratedChunk(
    OrchestratedChunkType Type,
    string? Text = null,
    DemoAction? Action = null);

/// <summary>
/// Types of chunks in the orchestrated stream.
/// </summary>
public enum OrchestratedChunkType
{
    /// <summary>
    /// Regular text to display in the chat.
    /// </summary>
    Text,

    /// <summary>
    /// Signal to show visual indicator at action target.
    /// </summary>
    ShowIndicator,

    /// <summary>
    /// Signal to execute the action after indicator delay.
    /// </summary>
    ExecuteAction,

    /// <summary>
    /// Stream has completed.
    /// </summary>
    Complete,

    /// <summary>
    /// An error occurred during processing.
    /// </summary>
    Error
}
