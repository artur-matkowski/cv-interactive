using System.Text.RegularExpressions;

namespace CvInteractive.Web.Services;

/// <summary>
/// Parses [[ACTION:type|param=value]] syntax from LLM responses.
/// </summary>
public partial class MarkdownActionParser : IActionParser
{
    // Matches [[ACTION:TYPE|param=value|param2=value2]]
    // Captures: 1=TYPE, 2=params string
    [GeneratedRegex(@"\[\[([A-Z]+):([^\]]*)\]\]", RegexOptions.Compiled)]
    private static partial Regex ActionPattern();

    // Partial match for buffering - detects start of potential action
    [GeneratedRegex(@"\[\[(?:[A-Z]*)?$", RegexOptions.Compiled)]
    private static partial Regex PartialActionPattern();

    private readonly ILogger<MarkdownActionParser> _logger;

    public MarkdownActionParser(ILogger<MarkdownActionParser> logger)
    {
        _logger = logger;
    }

    public ActionParseResult Parse(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return new ActionParseResult(string.Empty, null, string.Empty);
        }

        var match = ActionPattern().Match(text);

        if (!match.Success)
        {
            return new ActionParseResult(text, null, string.Empty);
        }

        var textBefore = text[..match.Index];
        var actionType = ParseActionType(match.Groups[1].Value);
        var parameters = ParseParameters(match.Groups[2].Value);
        var remaining = text[(match.Index + match.Length)..];

        var action = new DemoAction(actionType, parameters);

        _logger.LogDebug(
            "Parsed action: {Type} with {ParamCount} params at position {Position}",
            actionType, parameters.Count, match.Index);

        return new ActionParseResult(textBefore, action, remaining);
    }

    public bool HasPartialAction(string text)
    {
        if (string.IsNullOrEmpty(text))
            return false;

        // Check if text ends with a potential partial action
        // Look for [[ that hasn't been closed
        var lastOpenBracket = text.LastIndexOf("[[", StringComparison.Ordinal);
        if (lastOpenBracket < 0)
            return false;

        var afterBracket = text[lastOpenBracket..];

        // If we already have a complete action, it's not partial
        if (ActionPattern().IsMatch(afterBracket))
            return false;

        // Check if it looks like it could be the start of an action
        return PartialActionPattern().IsMatch(afterBracket) ||
               afterBracket.StartsWith("[[") && !afterBracket.Contains("]]");
    }

    private static DemoActionType ParseActionType(string type)
    {
        return type.ToUpperInvariant() switch
        {
            "CLICK" => DemoActionType.Click,
            "NAVIGATE" => DemoActionType.Navigate,
            "SCROLL" => DemoActionType.Scroll,
            "HIGHLIGHT" => DemoActionType.Highlight,
            "WAIT" => DemoActionType.Wait,
            "PROJECT" => DemoActionType.SelectProject,
            _ => DemoActionType.Unknown
        };
    }

    private static Dictionary<string, string> ParseParameters(string paramsString)
    {
        var parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(paramsString))
            return parameters;

        // Split by | but handle escaped pipes
        var parts = paramsString.Split('|', StringSplitOptions.RemoveEmptyEntries);

        foreach (var part in parts)
        {
            var equalsIndex = part.IndexOf('=');
            if (equalsIndex > 0)
            {
                var key = part[..equalsIndex].Trim();
                var value = part[(equalsIndex + 1)..].Trim();
                parameters[key] = value;
            }
        }

        return parameters;
    }
}
