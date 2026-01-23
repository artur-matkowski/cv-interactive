using System.Text.Json;
using CvInteractive.Core.Interfaces;

namespace CvInteractive.Core.Tools;

public class SelectProjectTool : ILlmTool
{
    private readonly IProjectRepository _projectRepository;

    public SelectProjectTool(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public string Name => "select_project";

    public string Description => "Select a project to display in the demo panel and set as the current context.";

    public JsonDocument ParametersSchema => JsonDocument.Parse("""
    {
        "type": "object",
        "properties": {
            "project_id": {
                "type": "integer",
                "description": "The ID of the project to select"
            }
        },
        "required": ["project_id"]
    }
    """);

    public async Task<string> ExecuteAsync(JsonElement parameters, ToolContext context, CancellationToken cancellationToken = default)
    {
        var projectId = parameters.GetProperty("project_id").GetInt32();
        var project = await _projectRepository.GetByIdWithDemoAsync(projectId);

        if (project == null)
        {
            return $"Project with ID {projectId} not found";
        }

        if (context.SelectProject != null)
        {
            await context.SelectProject(projectId);
        }

        var message = $"Selected project: {project.Name}";
        if (project.Demo != null)
        {
            message += " - Demo is now visible in the panel.";
        }
        else
        {
            message += " - This project does not have a demo available.";
        }

        return message;
    }
}
