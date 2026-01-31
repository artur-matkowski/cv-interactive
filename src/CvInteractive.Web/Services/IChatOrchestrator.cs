namespace CvInteractive.Web.Services;

/// <summary>
/// Orchestrates chat interactions with demo control capabilities.
/// Wraps the chat service to parse actions and coordinate timing.
/// </summary>
public interface IChatOrchestrator
{
    /// <summary>
    /// Processes a chat request using session-based conversation state.
    /// Handles phase transitions and context management automatically.
    /// </summary>
    IAsyncEnumerable<OrchestratedChunk> ProcessStreamAsync(
        string sessionId,
        string userMessage,
        OrchestratorContext context,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Processes a chat request with explicit messages (legacy/admin preview).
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
    DemoAction? Action = null,
    int? ProjectId = null);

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
    /// A project has been selected - triggers demo load.
    /// </summary>
    ProjectSelected,

    /// <summary>
    /// Stream has completed.
    /// </summary>
    Complete,

    /// <summary>
    /// An error occurred during processing.
    /// </summary>
    Error,

    /// <summary>
    /// Raw LLM output before any processing (for debugging).
    /// </summary>
    RawText
}
