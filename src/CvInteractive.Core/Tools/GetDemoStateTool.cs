using System.Text.Json;

namespace CvInteractive.Core.Tools;

public class GetDemoStateTool : ILlmTool
{
    public string Name => "get_demo_state";

    public string Description => "Get the current state of the demo including the current URL and scroll position.";

    public JsonDocument ParametersSchema => JsonDocument.Parse("""
    {
        "type": "object",
        "properties": {},
        "required": []
    }
    """);

    public Task<string> ExecuteAsync(JsonElement parameters, ToolContext context, CancellationToken cancellationToken = default)
    {
        if (context.GetDemoState == null)
        {
            return Task.FromResult("No demo is currently active");
        }

        var state = context.GetDemoState();
        return Task.FromResult($"Current URL: {state.url}, Scroll Position: ({state.scrollX}, {state.scrollY})");
    }
}
