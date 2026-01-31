using System.Collections.Concurrent;

namespace CvInteractive.Web.Services;

/// <summary>
/// In-memory demo state tracking per visitor session.
/// </summary>
public class DemoStateService : IDemoStateService
{
    private readonly ConcurrentDictionary<string, DemoStateEntry> _states = new();
    private readonly ILogger<DemoStateService> _logger;
    private readonly TimeSpan _stateExpiration = TimeSpan.FromHours(2);

    public DemoStateService(ILogger<DemoStateService> logger)
    {
        _logger = logger;
    }

    public DemoState? GetState(string sessionId)
    {
        if (_states.TryGetValue(sessionId, out var entry))
        {
            // Check if expired
            if (DateTime.UtcNow - entry.LastAccess > _stateExpiration)
            {
                _states.TryRemove(sessionId, out _);
                return null;
            }

            entry.LastAccess = DateTime.UtcNow;
            return entry.State;
        }

        return null;
    }

    public void UpdateState(string sessionId, DemoState state)
    {
        _states.AddOrUpdate(
            sessionId,
            _ => new DemoStateEntry { State = state, LastAccess = DateTime.UtcNow },
            (_, existing) =>
            {
                existing.State = state;
                existing.LastAccess = DateTime.UtcNow;
                return existing;
            });

        _logger.LogTrace("Demo state updated for session {SessionId}", sessionId);

        // Cleanup old entries periodically (simple approach)
        CleanupExpiredEntries();
    }

    public void RecordUserAction(string sessionId, string action)
    {
        var currentState = GetState(sessionId);

        var newState = currentState != null
            ? currentState with
            {
                LastUserAction = action,
                LastActionTime = DateTime.UtcNow
            }
            : new DemoState(
                CurrentUrl: "index.html",
                LastUserAction: action,
                LastActionTime: DateTime.UtcNow);

        UpdateState(sessionId, newState);

        _logger.LogDebug(
            "Recorded user action for session {SessionId}: {Action}",
            sessionId, action);
    }

    public void UpdateUrl(string sessionId, string url)
    {
        var currentState = GetState(sessionId);

        var newState = currentState != null
            ? currentState with { CurrentUrl = url }
            : new DemoState(CurrentUrl: url);

        UpdateState(sessionId, newState);

        _logger.LogDebug(
            "Updated URL for session {SessionId}: {Url}",
            sessionId, url);
    }

    public void SetCustomState(string sessionId, string key, object value)
    {
        var currentState = GetState(sessionId);

        var customState = currentState?.CustomState != null
            ? new Dictionary<string, object>(currentState.CustomState)
            : new Dictionary<string, object>();

        customState[key] = value;

        var newState = currentState != null
            ? currentState with { CustomState = customState }
            : new DemoState(CurrentUrl: "index.html", CustomState: customState);

        UpdateState(sessionId, newState);

        _logger.LogTrace(
            "Set custom state for session {SessionId}: {Key}",
            sessionId, key);
    }

    public void ClearState(string sessionId)
    {
        _states.TryRemove(sessionId, out _);
        _logger.LogDebug("Cleared state for session {SessionId}", sessionId);
    }

    private void CleanupExpiredEntries()
    {
        var expiredKeys = _states
            .Where(kvp => DateTime.UtcNow - kvp.Value.LastAccess > _stateExpiration)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var key in expiredKeys)
        {
            _states.TryRemove(key, out _);
        }

        if (expiredKeys.Count > 0)
        {
            _logger.LogDebug("Cleaned up {Count} expired demo state entries", expiredKeys.Count);
        }
    }

    private class DemoStateEntry
    {
        public DemoState State { get; set; } = new DemoState("index.html");
        public DateTime LastAccess { get; set; }
    }
}
