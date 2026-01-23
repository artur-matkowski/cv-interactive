using System.Text.Json;
using CvInteractive.Core.Interfaces;

namespace CvInteractive.Core.Tools;

public class QueryDemoDocsTool : ILlmTool
{
    private readonly IDocumentRepository _documentRepository;

    public QueryDemoDocsTool(IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
    }

    public string Name => "query_demo_docs";

    public string Description => "Search demo documentation for information about the demo's navigation structure, interactive elements, and user flows.";

    public JsonDocument ParametersSchema => JsonDocument.Parse("""
    {
        "type": "object",
        "properties": {
            "query": {
                "type": "string",
                "description": "The search query to find relevant demo documentation"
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
        var docs = await _documentRepository.SearchDemoDocumentsAsync(context.CurrentProjectId.Value, query);

        if (!docs.Any())
        {
            return "No matching demo documentation found";
        }

        var results = docs.Select(d => $"[{d.Filename}]\n{d.Content}");
        return string.Join("\n\n---\n\n", results);
    }
}
