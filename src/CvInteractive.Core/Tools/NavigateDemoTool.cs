using System.Text.Json;

namespace CvInteractive.Core.Tools;

public class NavigateDemoTool : ILlmTool
{
    public string Name => "navigate_demo";

    public string Description => "Navigate the demo iframe to a specific page or path within the current project's demo.";

    public JsonDocument ParametersSchema => JsonDocument.Parse("""
    {
        "type": "object",
        "properties": {
            "path": {
                "type": "string",
                "description": "The relative path to navigate to within the demo (e.g., 'about.html', 'pages/contact.html')"
            },
            "x": {
                "type": "integer",
                "description": "Optional X coordinate to highlight before navigation"
            },
            "y": {
                "type": "integer",
                "description": "Optional Y coordinate to highlight before navigation"
            }
        },
        "required": ["path"]
    }
    """);

    public async Task<string> ExecuteAsync(JsonElement parameters, ToolContext context, CancellationToken cancellationToken = default)
    {
        var path = parameters.GetProperty("path").GetString() ?? "";

        if (parameters.TryGetProperty("x", out var xElement) &&
            parameters.TryGetProperty("y", out var yElement) &&
            context.ShowPulsatingIndicator != null)
        {
            var x = xElement.GetInt32();
            var y = yElement.GetInt32();
            await context.ShowPulsatingIndicator(x, y);
        }

        if (context.NavigateDemo != null)
        {
            await context.NavigateDemo(path);
            return $"Successfully navigated to {path}";
        }

        return "Navigation failed: No demo is currently active";
    }
}
