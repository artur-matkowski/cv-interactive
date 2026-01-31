namespace CvInteractive.Web.Services.Conversation;

/// <summary>
/// Service for managing conversation state across requests.
/// </summary>
public interface IConversationStateService
{
    /// <summary>
    /// Gets or creates a conversation state for the given session.
    /// </summary>
    ConversationState GetOrCreate(string sessionId);

    /// <summary>
    /// Gets the conversation state for a session, or null if not found.
    /// </summary>
    ConversationState? Get(string sessionId);

    /// <summary>
    /// Creates a checkpoint at the current conversation position.
    /// </summary>
    void CreateCheckpoint(string sessionId);

    /// <summary>
    /// Rewinds the conversation to the last checkpoint, storing a summary of removed messages.
    /// </summary>
    /// <param name="sessionId">The session ID.</param>
    /// <param name="summary">Summary of the conversation segment being removed.</param>
    void RewindToCheckpoint(string sessionId, string? summary = null);

    /// <summary>
    /// Updates the conversation phase and optionally the selected project.
    /// </summary>
    void TransitionPhase(string sessionId, ConversationPhase newPhase, int? projectId = null);

    /// <summary>
    /// Adds a user message to the conversation.
    /// </summary>
    void AddUserMessage(string sessionId, string content);

    /// <summary>
    /// Adds an assistant message to the conversation.
    /// </summary>
    void AddAssistantMessage(string sessionId, string content);

    /// <summary>
    /// Clears the state for a session.
    /// </summary>
    void Clear(string sessionId);
}
