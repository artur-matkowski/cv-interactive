namespace CvInteractive.Core.Interfaces;

public interface ILlmService
{
    IAsyncEnumerable<string> StreamChatAsync(string sessionId, string userMessage, CancellationToken cancellationToken = default);
    Task<string> GetGreetingAsync(string sessionId, CancellationToken cancellationToken = default);
    IAsyncEnumerable<string> StreamGreetingAsync(string sessionId, CancellationToken cancellationToken = default);
}
