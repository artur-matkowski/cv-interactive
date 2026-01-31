using System.Text;

namespace CvInteractive.Web.Services.Conversation;

/// <summary>
/// LLM-based conversation summarization service.
/// </summary>
public class SummaryService : ISummaryService
{
    private readonly IChatService _chatService;
    private readonly ILogger<SummaryService> _logger;

    private const string SummarizationPrompt = """
        Summarize the following conversation segment concisely. Focus on:
        1. What project(s) were discussed
        2. Key topics or features the user was interested in
        3. Any important context for continuing the conversation

        Write the summary in 2-3 sentences. Use third person ("The visitor..." not "You...").
        Respond with ONLY the summary text, no additional formatting.
        """;

    public SummaryService(IChatService chatService, ILogger<SummaryService> logger)
    {
        _chatService = chatService;
        _logger = logger;
    }

    public async Task<string?> SummarizeAsync(
        IReadOnlyList<ConversationMessage> messages,
        int fromIndex,
        int toIndex,
        CancellationToken cancellationToken = default)
    {
        if (messages.Count == 0 || fromIndex >= toIndex || fromIndex >= messages.Count)
        {
            _logger.LogDebug(
                "Nothing to summarize: messages={Count}, from={From}, to={To}",
                messages.Count, fromIndex, toIndex);
            return null;
        }

        // Clamp toIndex to actual message count
        toIndex = Math.Min(toIndex, messages.Count);

        // Build conversation text for summarization
        var conversationText = new StringBuilder();

        for (var i = fromIndex; i < toIndex; i++)
        {
            var msg = messages[i];
            var role = msg.Role == ChatRole.User ? "User" : "Assistant";
            conversationText.AppendLine($"{role}: {msg.Content}");
        }

        if (conversationText.Length == 0)
        {
            return null;
        }

        _logger.LogDebug(
            "Summarizing {Count} messages ({Length} chars)",
            toIndex - fromIndex, conversationText.Length);

        var requestMessages = new List<ChatMessage>
        {
            new(ChatRole.User, $"Conversation to summarize:\n\n{conversationText}")
        };

        var config = new ChatConfiguration
        {
            SystemPrompt = SummarizationPrompt,
            MaxTokens = 150,
            Temperature = 0.3
        };

        var summaryBuilder = new StringBuilder();

        try
        {
            await foreach (var chunk in _chatService.SendMessageStreamingAsync(
                requestMessages, config, cancellationToken))
            {
                summaryBuilder.Append(chunk);
            }

            var summary = summaryBuilder.ToString().Trim();

            _logger.LogDebug("Generated summary: {Length} chars", summary.Length);
            return summary;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to summarize conversation");
            return null;
        }
    }
}
