namespace CvInteractive.Web.Services;

/// <summary>
/// Service for interacting with LLM chat providers.
/// </summary>
public interface IChatService
{
    /// <summary>
    /// Sends a message to the LLM and streams the response.
    /// </summary>
    /// <param name="messages">The conversation history including the new message.</param>
    /// <param name="configuration">Chat configuration including system prompt and context.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Async enumerable of response chunks for streaming.</returns>
    IAsyncEnumerable<string> SendMessageStreamingAsync(
        IReadOnlyList<ChatMessage> messages,
        ChatConfiguration configuration,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a message to the LLM and streams the response with caller context for tracking.
    /// </summary>
    /// <param name="messages">The conversation history including the new message.</param>
    /// <param name="configuration">Chat configuration including system prompt and context.</param>
    /// <param name="context">Caller context for usage tracking.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Async enumerable of response chunks for streaming.</returns>
    IAsyncEnumerable<string> SendMessageStreamingAsync(
        IReadOnlyList<ChatMessage> messages,
        ChatConfiguration configuration,
        ChatCallerContext context,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Context about the caller for usage tracking.
/// </summary>
public class ChatCallerContext
{
    /// <summary>
    /// The slug associated with this request. Null for admin preview.
    /// </summary>
    public string? Slug { get; set; }

    /// <summary>
    /// Whether to use dynamic configuration from the database.
    /// If false, uses the configuration passed to the method.
    /// </summary>
    public bool UseDynamicConfig { get; set; } = true;
}

/// <summary>
/// Represents a message in the chat conversation.
/// </summary>
public record ChatMessage(ChatRole Role, string Content);

/// <summary>
/// Role of the message sender.
/// </summary>
public enum ChatRole
{
    System,
    User,
    Assistant
}

/// <summary>
/// Configuration for the chat session including system prompt and context documents.
/// </summary>
public class ChatConfiguration
{
    /// <summary>
    /// System prompt that defines the LLM's behavior.
    /// </summary>
    public string SystemPrompt { get; set; } = string.Empty;

    /// <summary>
    /// Additional context documents the LLM should consider.
    /// </summary>
    public string ContextDocuments { get; set; } = string.Empty;

    /// <summary>
    /// Maximum tokens for the response.
    /// </summary>
    public int MaxTokens { get; set; } = 2048;

    /// <summary>
    /// Temperature for response randomness (0.0 to 2.0).
    /// </summary>
    public double Temperature { get; set; } = 0.7;
}
