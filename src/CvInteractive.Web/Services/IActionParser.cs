namespace CvInteractive.Web.Services;

/// <summary>
/// Parser for extracting demo control actions from LLM response text.
/// </summary>
public interface IActionParser
{
    /// <summary>
    /// Parses text looking for action commands.
    /// Returns text before the action, the action itself, and remaining text.
    /// </summary>
    ActionParseResult Parse(string text);

    /// <summary>
    /// Checks if text contains a partial action start that needs more characters.
    /// </summary>
    bool HasPartialAction(string text);
}

/// <summary>
/// Result of parsing text for actions.
/// </summary>
public record ActionParseResult(
    string TextBeforeAction,
    DemoAction? Action,
    string RemainingText);

/// <summary>
/// Represents a parsed demo control action.
/// </summary>
public record DemoAction(
    DemoActionType Type,
    Dictionary<string, string> Parameters)
{
    /// <summary>
    /// Gets a parameter value or null if not present.
    /// </summary>
    public string? GetParameter(string name) =>
        Parameters.TryGetValue(name, out var value) ? value : null;

    /// <summary>
    /// Gets a parameter value or a default if not present.
    /// </summary>
    public string GetParameterOrDefault(string name, string defaultValue) =>
        Parameters.TryGetValue(name, out var value) ? value : defaultValue;
}

/// <summary>
/// Types of demo control actions.
/// </summary>
public enum DemoActionType
{
    Unknown,
    Click,
    Navigate,
    Scroll,
    Highlight,
    Wait,
    /// <summary>
    /// Project selection marker [[PROJECT:id=X]].
    /// Triggers phase transition to ProjectSelected.
    /// </summary>
    SelectProject
}
