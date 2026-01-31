namespace CvInteractive.Web.Services.Conversation;

/// <summary>
/// Builds LLM context based on the current conversation phase.
/// </summary>
public interface IPhasedContextBuilder
{
    /// <summary>
    /// Builds the complete context for the LLM based on conversation state.
    /// </summary>
    /// <param name="state">Current conversation state.</param>
    /// <param name="demoState">Current demo state (for Exploring phase).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Chat configuration with phase-appropriate context.</returns>
    Task<PhasedContext> BuildContextAsync(
        ConversationState state,
        DemoState? demoState = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the demo control instructions for project exploration.
    /// </summary>
    string GetDemoControlInstructions();
}

/// <summary>
/// Context built for a specific conversation phase.
/// </summary>
public record PhasedContext(
    string SystemPrompt,
    string ContextDocuments,
    ConversationPhase Phase);
