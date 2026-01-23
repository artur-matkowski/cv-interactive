using System.Collections.Concurrent;
using CvInteractive.Core.Interfaces;

namespace CvInteractive.Core.Services;

public class ContextManager : IContextManager
{
    private const int MaxTokens = 20000;
    private const int TokensPerChar = 4;

    private readonly ConcurrentDictionary<string, SessionContext> _sessions = new();

    public void AddMessage(string sessionId, string role, string content)
    {
        var session = GetOrCreateSession(sessionId);
        session.Messages.Add(new ChatMessage(role, content, DateTime.UtcNow));
    }

    public void AddUserAction(string sessionId, string action)
    {
        var session = GetOrCreateSession(sessionId);
        session.UserActions.Add($"[{DateTime.UtcNow:HH:mm:ss}] {action}");

        if (session.UserActions.Count > 50)
        {
            session.UserActions.RemoveAt(0);
        }
    }

    public IReadOnlyList<ChatMessage> GetMessages(string sessionId)
    {
        var session = GetOrCreateSession(sessionId);
        return session.Messages.AsReadOnly();
    }

    public int GetTokenCount(string sessionId)
    {
        var session = GetOrCreateSession(sessionId);
        return session.Messages.Sum(m => EstimateTokens(m.Content));
    }

    public async Task<bool> CheckAndSummarizeIfNeededAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        var tokenCount = GetTokenCount(sessionId);
        if (tokenCount < MaxTokens)
        {
            return false;
        }

        var session = GetOrCreateSession(sessionId);
        var summary = await SummarizeConversationAsync(session.Messages, cancellationToken);

        var keepCount = Math.Max(2, session.Messages.Count / 4);
        var recentMessages = session.Messages.TakeLast(keepCount).ToList();

        session.Messages.Clear();
        session.Messages.Add(new ChatMessage("system", $"[Previous conversation summary: {summary}]", DateTime.UtcNow));
        session.Messages.AddRange(recentMessages);

        return true;
    }

    public void ClearSession(string sessionId)
    {
        _sessions.TryRemove(sessionId, out _);
    }

    private SessionContext GetOrCreateSession(string sessionId)
    {
        return _sessions.GetOrAdd(sessionId, _ => new SessionContext());
    }

    private static int EstimateTokens(string text)
    {
        return (text.Length + TokensPerChar - 1) / TokensPerChar;
    }

    private Task<string> SummarizeConversationAsync(List<ChatMessage> messages, CancellationToken cancellationToken)
    {
        var topics = new HashSet<string>();
        var keyPoints = new List<string>();

        foreach (var msg in messages.Where(m => m.Role == "user"))
        {
            var words = msg.Content.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Any(w => w.Contains("project"))) topics.Add("projects");
            if (words.Any(w => w.Contains("demo"))) topics.Add("demo walkthroughs");
            if (words.Any(w => w.Contains("skill") || w.Contains("experience"))) topics.Add("skills and experience");
            if (words.Any(w => w.Contains("contact"))) topics.Add("contact information");
        }

        var summary = $"The conversation covered: {string.Join(", ", topics.DefaultIfEmpty("general portfolio discussion"))}. " +
                      $"Total exchanges: {messages.Count(m => m.Role == "user")} user messages.";

        return Task.FromResult(summary);
    }

    private class SessionContext
    {
        public List<ChatMessage> Messages { get; } = new();
        public List<string> UserActions { get; } = new();
    }
}
