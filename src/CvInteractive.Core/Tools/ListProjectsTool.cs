using System.Text.Json;
using CvInteractive.Core.Interfaces;

namespace CvInteractive.Core.Tools;

public class ListProjectsTool : ILlmTool
{
    private readonly IProjectRepository _projectRepository;

    public ListProjectsTool(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public string Name => "list_projects";

    public string Description => "Get a list of all available projects in the portfolio.";

    public JsonDocument ParametersSchema => JsonDocument.Parse("""
    {
        "type": "object",
        "properties": {},
        "required": []
    }
    """);

    public async Task<string> ExecuteAsync(JsonElement parameters, ToolContext context, CancellationToken cancellationToken = default)
    {
        var projects = await _projectRepository.GetAllAsync();

        if (!projects.Any())
        {
            return "No projects are currently available";
        }

        var projectList = projects.Select(p =>
            $"- {p.Name} (ID: {p.Id}){(p.Demo != null ? " [Demo Available]" : "")}: {p.Description}");

        return "Available projects:\n" + string.Join("\n", projectList);
    }
}
