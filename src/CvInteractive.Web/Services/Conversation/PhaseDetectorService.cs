using System.Text.RegularExpressions;

namespace CvInteractive.Web.Services.Conversation;

/// <summary>
/// Detects phase transitions from [[PROJECT:id=X]] markers in LLM responses.
/// </summary>
public partial class PhaseDetectorService : IPhaseDetectorService
{
    // Matches [[PROJECT:id=123]]
    [GeneratedRegex(@"\[\[PROJECT:id=(\d+)\]\]", RegexOptions.Compiled)]
    private static partial Regex ProjectMarkerPattern();

    // Partial marker detection for buffering
    [GeneratedRegex(@"\[\[PROJECT(?::|:id=\d*)?$", RegexOptions.Compiled)]
    private static partial Regex PartialProjectMarkerPattern();

    private readonly ILogger<PhaseDetectorService> _logger;

    public PhaseDetectorService(ILogger<PhaseDetectorService> logger)
    {
        _logger = logger;
    }

    public PhaseTransition? DetectTransition(string text)
    {
        if (string.IsNullOrEmpty(text))
            return null;

        var match = ProjectMarkerPattern().Match(text);

        if (!match.Success)
            return null;

        if (int.TryParse(match.Groups[1].Value, out var projectId))
        {
            _logger.LogDebug("Detected project selection: {ProjectId}", projectId);
            return new PhaseTransition(ConversationPhase.ProjectSelected, projectId);
        }

        _logger.LogWarning("Failed to parse project ID from marker: {Match}", match.Value);
        return null;
    }

    public bool HasPartialMarker(string text)
    {
        if (string.IsNullOrEmpty(text))
            return false;

        // Check if text ends with potential partial PROJECT marker
        var lastOpenBracket = text.LastIndexOf("[[", StringComparison.Ordinal);
        if (lastOpenBracket < 0)
            return false;

        var afterBracket = text[lastOpenBracket..];

        // If we already have a complete marker, not partial
        if (ProjectMarkerPattern().IsMatch(afterBracket))
            return false;

        // Check for partial patterns like [[PROJECT, [[PROJECT:, [[PROJECT:id=
        return PartialProjectMarkerPattern().IsMatch(afterBracket) ||
               (afterBracket.StartsWith("[[PROJECT") && !afterBracket.Contains("]]"));
    }

    public string StripMarker(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        // Only strip marker if it exists
        if (!ProjectMarkerPattern().IsMatch(text))
            return text;

        // Remove the marker and any surrounding whitespace
        var result = ProjectMarkerPattern().Replace(text, "");

        // Clean up any trailing whitespace that was adjacent to the marker
        return result.TrimEnd();
    }
}
