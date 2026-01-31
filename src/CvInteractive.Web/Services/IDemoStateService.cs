namespace CvInteractive.Web.Services;

/// <summary>
/// Service for tracking demo state per visitor session.
/// </summary>
public interface IDemoStateService
{
    /// <summary>
    /// Gets the current demo state for a session.
    /// </summary>
    DemoState? GetState(string sessionId);

    /// <summary>
    /// Updates the demo state for a session.
    /// </summary>
    void UpdateState(string sessionId, DemoState state);

    /// <summary>
    /// Records a user action in the demo.
    /// </summary>
    void RecordUserAction(string sessionId, string action);

    /// <summary>
    /// Updates the current URL for a session.
    /// </summary>
    void UpdateUrl(string sessionId, string url);

    /// <summary>
    /// Sets custom state data for a session.
    /// </summary>
    void SetCustomState(string sessionId, string key, object value);

    /// <summary>
    /// Clears the state for a session.
    /// </summary>
    void ClearState(string sessionId);
}
