namespace CvInteractive.Web.Services.Conversation;

/// <summary>
/// Phases of a visitor conversation with the portfolio assistant.
/// </summary>
public enum ConversationPhase
{
    /// <summary>
    /// Initial phase showing project index only (~800 tokens).
    /// Visitor browses available projects.
    /// </summary>
    Index,

    /// <summary>
    /// Project selected - full documentation loaded (~4000 tokens).
    /// Demo iframe begins loading.
    /// </summary>
    ProjectSelected,

    /// <summary>
    /// Active exploration with demo state updates.
    /// Same context as ProjectSelected plus live demo state.
    /// </summary>
    Exploring
}

/// <summary>
/// Represents a message in the conversation with role tracking.
/// </summary>
public record ConversationMessage(
    ChatRole Role,
    string Content,
    DateTime Timestamp)
{
    /// <summary>
    /// Creates a user message.
    /// </summary>
    public static ConversationMessage User(string content) =>
        new(ChatRole.User, content, DateTime.UtcNow);

    /// <summary>
    /// Creates an assistant message.
    /// </summary>
    public static ConversationMessage Assistant(string content) =>
        new(ChatRole.Assistant, content, DateTime.UtcNow);
}

/// <summary>
/// Tracks the state of a visitor's conversation session.
/// </summary>
public class ConversationState
{
    /// <summary>
    /// Unique identifier for this conversation session.
    /// </summary>
    public string SessionId { get; set; } = string.Empty;

    /// <summary>
    /// Current phase of the conversation.
    /// </summary>
    public ConversationPhase CurrentPhase { get; set; } = ConversationPhase.Index;

    /// <summary>
    /// Currently selected project ID. Null during Index phase.
    /// </summary>
    public int? SelectedProjectId { get; set; }

    /// <summary>
    /// Full conversation message history.
    /// </summary>
    public List<ConversationMessage> Messages { get; set; } = new();

    /// <summary>
    /// Last checkpoint saved (for context rewind on project switch).
    /// </summary>
    public ConversationCheckpoint? LastCheckpoint { get; set; }

    /// <summary>
    /// When the conversation started.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When the conversation was last active.
    /// </summary>
    public DateTime LastActivityAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Adds a message to the conversation and updates activity timestamp.
    /// </summary>
    public void AddMessage(ConversationMessage message)
    {
        Messages.Add(message);
        LastActivityAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Gets messages as ChatMessage records for the LLM API.
    /// </summary>
    public IReadOnlyList<ChatMessage> GetChatMessages() =>
        Messages.Select(m => new ChatMessage(m.Role, m.Content)).ToList();
}

/// <summary>
/// A checkpoint saved before project transitions for potential rewind.
/// </summary>
public class ConversationCheckpoint
{
    /// <summary>
    /// Index in the message list where this checkpoint was created.
    /// </summary>
    public int MessageIndex { get; set; }

    /// <summary>
    /// Project that was active when checkpoint was created.
    /// </summary>
    public int? ProjectId { get; set; }

    /// <summary>
    /// LLM-generated summary of the conversation up to this point.
    /// </summary>
    public string? ConversationSummary { get; set; }

    /// <summary>
    /// When the checkpoint was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Result of a phase transition detection.
/// </summary>
public record PhaseTransition(
    ConversationPhase NewPhase,
    int? TargetProjectId = null);
