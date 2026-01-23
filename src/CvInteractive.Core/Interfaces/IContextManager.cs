namespace CvInteractive.Core.Interfaces;

public record ChatMessage(string Role, string Content, DateTime Timestamp);

public interface IContextManager
{
    void AddMessage(string sessionId, string role, string content);
    void AddUserAction(string sessionId, string action);
    IReadOnlyList<ChatMessage> GetMessages(string sessionId);
    int GetTokenCount(string sessionId);
    Task<bool> CheckAndSummarizeIfNeededAsync(string sessionId, CancellationToken cancellationToken = default);
    void ClearSession(string sessionId);
}
