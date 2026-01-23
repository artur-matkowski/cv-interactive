using System.Text.Json;

namespace CvInteractive.Core.Tools;

public interface ILlmTool
{
    string Name { get; }
    string Description { get; }
    JsonDocument ParametersSchema { get; }
    Task<string> ExecuteAsync(JsonElement parameters, ToolContext context, CancellationToken cancellationToken = default);
}

public class ToolContext
{
    public string SessionId { get; set; } = string.Empty;
    public int? CurrentProjectId { get; set; }
    public Func<string, Task>? NavigateDemo { get; set; }
    public Func<int, int, Task>? ShowPulsatingIndicator { get; set; }
    public Func<(string url, int scrollX, int scrollY)>? GetDemoState { get; set; }
    public Func<int, Task>? SelectProject { get; set; }
}
