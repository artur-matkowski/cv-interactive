using System.Collections.Concurrent;

namespace CvInteractive.Web.Services.Conversation;

/// <summary>
/// In-memory conversation state management with automatic cleanup.
/// </summary>
public class ConversationStateService : IConversationStateService, IDisposable
{
    private readonly ConcurrentDictionary<string, ConversationState> _states = new();
    private readonly ILogger<ConversationStateService> _logger;
    private readonly Timer _cleanupTimer;

    // Sessions expire after 30 minutes of inactivity
    private static readonly TimeSpan SessionTimeout = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan CleanupInterval = TimeSpan.FromMinutes(5);

    public ConversationStateService(ILogger<ConversationStateService> logger)
    {
        _logger = logger;
        _cleanupTimer = new Timer(CleanupExpiredSessions, null, CleanupInterval, CleanupInterval);
    }

    public ConversationState GetOrCreate(string sessionId)
    {
        return _states.GetOrAdd(sessionId, id =>
        {
            _logger.LogDebug("Creating new conversation state for session {SessionId}", id);
            return new ConversationState
            {
                SessionId = id,
                CurrentPhase = ConversationPhase.Index
            };
        });
    }

    public ConversationState? Get(string sessionId)
    {
        return _states.TryGetValue(sessionId, out var state) ? state : null;
    }

    public void CreateCheckpoint(string sessionId)
    {
        var state = GetOrCreate(sessionId);

        state.LastCheckpoint = new ConversationCheckpoint
        {
            MessageIndex = state.Messages.Count,
            ProjectId = state.SelectedProjectId,
            CreatedAt = DateTime.UtcNow
        };

        _logger.LogDebug(
            "Created checkpoint for session {SessionId} at message {Index}",
            sessionId, state.LastCheckpoint.MessageIndex);
    }

    public void RewindToCheckpoint(string sessionId, string? summary = null)
    {
        var state = GetOrCreate(sessionId);

        if (state.LastCheckpoint == null)
        {
            _logger.LogWarning("No checkpoint to rewind to for session {SessionId}", sessionId);
            return;
        }

        var checkpoint = state.LastCheckpoint;
        var removedCount = state.Messages.Count - checkpoint.MessageIndex;

        if (removedCount > 0)
        {
            // Store summary before truncating
            checkpoint.ConversationSummary = summary;

            // Truncate messages to checkpoint position
            state.Messages = state.Messages.Take(checkpoint.MessageIndex).ToList();

            _logger.LogDebug(
                "Rewound session {SessionId} to checkpoint, removed {Count} messages",
                sessionId, removedCount);
        }

        // Reset to Index phase after rewind
        state.CurrentPhase = ConversationPhase.Index;
        state.SelectedProjectId = null;
        state.LastActivityAt = DateTime.UtcNow;
    }

    public void TransitionPhase(string sessionId, ConversationPhase newPhase, int? projectId = null)
    {
        var state = GetOrCreate(sessionId);

        var oldPhase = state.CurrentPhase;
        state.CurrentPhase = newPhase;

        if (projectId.HasValue)
        {
            state.SelectedProjectId = projectId.Value;
        }

        state.LastActivityAt = DateTime.UtcNow;

        _logger.LogInformation(
            "Phase transitioned: Session={SessionId}, {OldPhase} -> {NewPhase}, ProjectId={ProjectId}",
            sessionId, oldPhase, newPhase, projectId);

        // Verify state was updated
        var verifyState = Get(sessionId);
        _logger.LogDebug(
            "Verified state: Phase={Phase}, ProjectId={ProjectId}",
            verifyState?.CurrentPhase, verifyState?.SelectedProjectId);
    }

    public void AddUserMessage(string sessionId, string content)
    {
        var state = GetOrCreate(sessionId);
        state.AddMessage(ConversationMessage.User(content));
    }

    public void AddAssistantMessage(string sessionId, string content)
    {
        var state = GetOrCreate(sessionId);
        state.AddMessage(ConversationMessage.Assistant(content));
    }

    public void Clear(string sessionId)
    {
        if (_states.TryRemove(sessionId, out _))
        {
            _logger.LogDebug("Cleared conversation state for session {SessionId}", sessionId);
        }
    }

    private void CleanupExpiredSessions(object? state)
    {
        var cutoff = DateTime.UtcNow - SessionTimeout;
        var expiredSessions = _states
            .Where(kvp => kvp.Value.LastActivityAt < cutoff)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var sessionId in expiredSessions)
        {
            if (_states.TryRemove(sessionId, out _))
            {
                _logger.LogDebug("Expired conversation state for session {SessionId}", sessionId);
            }
        }

        if (expiredSessions.Count > 0)
        {
            _logger.LogInformation(
                "Cleaned up {Count} expired conversation sessions, {Remaining} active",
                expiredSessions.Count, _states.Count);
        }
    }

    public void Dispose()
    {
        _cleanupTimer.Dispose();
    }
}
