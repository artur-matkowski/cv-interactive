using System.Text;
using System.Text.Json;
using CvInteractive.Web.Data;
using CvInteractive.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Web.Services;

/// <summary>
/// Service for assembling project-specific context for LLM conversations.
/// </summary>
public class ProjectContextService : IProjectContextService
{
    private readonly AppDbContext _db;
    private readonly IProjectStorageService _projectStorage;
    private readonly IDocumentStorageService _globalDocs;
    private readonly ILogger<ProjectContextService> _logger;

    private const string DemoControlInstructions = """
        ## Demo Control Capabilities

        You can control the demo using action commands embedded in your responses.
        Use this syntax: [[ACTION:type|param=value|param2=value2]]

        Available actions:
        - [[CLICK:selector=CSS_SELECTOR]] - Click an element in the demo
        - [[NAVIGATE:url=PAGE_URL]] - Navigate to a different page in the demo
        - [[SCROLL:selector=CSS_SELECTOR]] - Scroll an element into view
        - [[HIGHLIGHT:selector=CSS_SELECTOR|duration=MS]] - Highlight an element (default 2000ms)
        - [[WAIT:ms=MILLISECONDS]] - Pause before continuing (max 5000ms)

        Guidelines for demo control:
        1. Always narrate what you're about to do BEFORE the action command
        2. Place the action command immediately after your narration text
        3. Continue your explanation after the action executes

        Example response:
        "Let me show you the dashboard. I'll click the refresh button [[CLICK:selector=#refresh-btn]] to update the data. Notice how the metrics panel updates with the latest values."

        Important:
        - Use valid CSS selectors that exist in the demo
        - Keep walkthroughs natural and conversational
        - If the user asks a question, answer it before performing actions
        - Actions execute with a brief visual indicator showing the target element
        """;

    public ProjectContextService(
        AppDbContext db,
        IProjectStorageService projectStorage,
        IDocumentStorageService globalDocs,
        ILogger<ProjectContextService> logger)
    {
        _db = db;
        _projectStorage = projectStorage;
        _globalDocs = globalDocs;
        _logger = logger;
    }

    public async Task<string> GetProjectContextAsync(int projectId, CancellationToken cancellationToken = default)
    {
        var project = await _db.Projects
            .Include(p => p.Documents)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);

        if (project == null)
        {
            _logger.LogWarning("Project not found for context: {ProjectId}", projectId);
            return string.Empty;
        }

        _logger.LogInformation(
            "GetProjectContextAsync: ProjectId={ProjectId}, Documents={Count}",
            projectId, project.Documents.Count);

        return await BuildProjectDocsContextAsync(project, cancellationToken);
    }

    public async Task<string> BuildFullContextAsync(
        int projectId,
        DemoState? currentDemoState = null,
        CancellationToken cancellationToken = default)
    {
        var contextBuilder = new StringBuilder();

        // 1. Project documentation (DEMO.md first, then technical docs)
        var projectDocs = await GetProjectContextAsync(projectId, cancellationToken);
        if (!string.IsNullOrWhiteSpace(projectDocs))
        {
            contextBuilder.AppendLine("## Project Documentation");
            contextBuilder.AppendLine();
            contextBuilder.AppendLine(projectDocs);
            contextBuilder.AppendLine();
        }

        // 2. Current demo state
        if (currentDemoState != null)
        {
            contextBuilder.AppendLine("## Current Demo State");
            contextBuilder.AppendLine();
            contextBuilder.AppendLine($"- Current URL: {currentDemoState.CurrentUrl}");

            if (!string.IsNullOrEmpty(currentDemoState.LastUserAction))
            {
                var timeSince = currentDemoState.LastActionTime.HasValue
                    ? $" ({(int)(DateTime.UtcNow - currentDemoState.LastActionTime.Value).TotalSeconds}s ago)"
                    : "";
                contextBuilder.AppendLine($"- Last user action: {currentDemoState.LastUserAction}{timeSince}");
            }

            if (currentDemoState.CustomState?.Count > 0)
            {
                contextBuilder.AppendLine($"- Custom state: {JsonSerializer.Serialize(currentDemoState.CustomState)}");
            }

            contextBuilder.AppendLine();
        }

        // 3. Global context documents
        var globalDocs = await _globalDocs.GetAllDocumentsAsContextAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(globalDocs))
        {
            contextBuilder.AppendLine("## Global Context");
            contextBuilder.AppendLine();
            contextBuilder.AppendLine(globalDocs);
        }

        var fullContext = contextBuilder.ToString();

        _logger.LogDebug(
            "Built full context for project {ProjectId}: {Length} chars",
            projectId, fullContext.Length);

        return fullContext;
    }

    public string GetDemoControlInstructions() => DemoControlInstructions;

    private async Task<string> BuildProjectDocsContextAsync(Project project, CancellationToken cancellationToken)
    {
        var contextBuilder = new StringBuilder();

        // Add project metadata
        contextBuilder.AppendLine($"### Project: {project.Name}");
        contextBuilder.AppendLine();
        contextBuilder.AppendLine($"**Type:** {project.Type}");
        contextBuilder.AppendLine();
        contextBuilder.AppendLine($"**Description:** {project.Description}");
        contextBuilder.AppendLine();

        // Load documents in order (DEMO.md first via SortOrder)
        var orderedDocs = project.Documents
            .OrderBy(d => d.SortOrder)
            .ThenBy(d => d.FileName)
            .ToList();

        if (orderedDocs.Count == 0)
        {
            _logger.LogWarning(
                "No documents found for project {ProjectId} ({Name})",
                project.Id, project.Name);
            return contextBuilder.ToString();
        }

        foreach (var doc in orderedDocs)
        {
            try
            {
                var content = await _projectStorage.ReadDocContentAsync(project.Id, doc.FileName, cancellationToken);

                contextBuilder.AppendLine($"### {doc.Title} ({doc.FileName})");
                contextBuilder.AppendLine();
                contextBuilder.AppendLine(content);
                contextBuilder.AppendLine();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to read document {FileName} for project {ProjectId}",
                    doc.FileName, project.Id);
            }
        }

        var context = contextBuilder.ToString();

        _logger.LogDebug(
            "Built project context for project {ProjectId}: {DocCount} docs, {Length} chars",
            project.Id, orderedDocs.Count, context.Length);

        return context;
    }
}
