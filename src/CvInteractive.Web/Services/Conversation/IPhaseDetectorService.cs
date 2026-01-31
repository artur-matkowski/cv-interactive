namespace CvInteractive.Web.Services.Conversation;

/// <summary>
/// Service for detecting conversation phase transitions from LLM responses.
/// </summary>
public interface IPhaseDetectorService
{
    /// <summary>
    /// Detects if the text contains a project selection marker.
    /// </summary>
    /// <param name="text">Text to check for [[PROJECT:id=X]] marker.</param>
    /// <returns>Phase transition with target project ID, or null if no transition.</returns>
    PhaseTransition? DetectTransition(string text);

    /// <summary>
    /// Checks if text may contain a partial project marker (for buffering).
    /// </summary>
    bool HasPartialMarker(string text);

    /// <summary>
    /// Removes the project marker from text for display.
    /// </summary>
    string StripMarker(string text);
}
