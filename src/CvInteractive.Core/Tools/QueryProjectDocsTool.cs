using System.Text.Json;
using CvInteractive.Core.Interfaces;

namespace CvInteractive.Core.Tools;

public class QueryProjectDocsTool : ILlmTool
{
    private readonly IDocumentRepository _documentRepository;

    public QueryProjectDocsTool(IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
    }

    public string Name => "query_project_docs";

    public string Description => "Search project documentation for information about the project's features, architecture, or implementation.";

    public JsonDocument ParametersSchema => JsonDocument.Parse("""
    {
        "type": "object",
        "properties": {
            "query": {
                "type": "string",
                "description": "The search query to find relevant documentation"
            }
        },
        "required": ["query"]
    }
    """);

    public async Task<string> ExecuteAsync(JsonElement parameters, ToolContext context, CancellationToken cancellationToken = default)
    {
        if (!context.CurrentProjectId.HasValue)
        {
            return "No project is currently selected";
        }

        var query = parameters.GetProperty("query").GetString() ?? "";
        var docs = await _documentRepository.SearchProjectDocumentsAsync(context.CurrentProjectId.Value, query);

        if (!docs.Any())
        {
            return "No matching documentation found";
        }

        var results = docs.Select(d => $"[{d.Filename}]\n{d.Content}");
        return string.Join("\n\n---\n\n", results);
    }
}
