namespace CvInteractive.Web.Services.Conversation;

/// <summary>
/// Service for summarizing conversation segments.
/// </summary>
public interface ISummaryService
{
    /// <summary>
    /// Summarizes a segment of the conversation for context preservation.
    /// </summary>
    /// <param name="messages">Messages to summarize.</param>
    /// <param name="fromIndex">Start index (inclusive).</param>
    /// <param name="toIndex">End index (exclusive).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Summary text, or null if summarization fails.</returns>
    Task<string?> SummarizeAsync(
        IReadOnlyList<ConversationMessage> messages,
        int fromIndex,
        int toIndex,
        CancellationToken cancellationToken = default);
}
