using System.Text;
using CvInteractive.Web.Data;
using CvInteractive.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Web.Services.Conversation;

/// <summary>
/// Manages project index entries for the Index conversation phase.
/// </summary>
public class ProjectIndexService : IProjectIndexService
{
    private readonly AppDbContext _dbContext;
    private readonly IProjectContextService _projectContextService;
    private readonly IChatService _chatService;
    private readonly ISystemPromptService _promptService;
    private readonly ILogger<ProjectIndexService> _logger;

    public ProjectIndexService(
        AppDbContext dbContext,
        IProjectContextService projectContextService,
        IChatService chatService,
        ISystemPromptService promptService,
        ILogger<ProjectIndexService> logger)
    {
        _dbContext = dbContext;
        _projectContextService = projectContextService;
        _chatService = chatService;
        _promptService = promptService;
        _logger = logger;
    }

    public async Task<string> GetIndexContentAsync(CancellationToken cancellationToken = default)
    {
        var projects = await GetProjectsAsync(cancellationToken);

        if (projects.Count == 0)
        {
            return "No projects are currently available.";
        }

        var sb = new StringBuilder();
        sb.AppendLine("# Available Projects");
        sb.AppendLine();

        foreach (var project in projects)
        {
            sb.AppendLine($"## {project.Name} (ID: {project.Id})");
            sb.AppendLine($"**Type:** {project.Type}");
            if (project.HasDemo)
            {
                sb.AppendLine("**Demo:** Available");
            }
            sb.AppendLine();
            sb.AppendLine(project.Summary);
            sb.AppendLine();
        }

        return sb.ToString();
    }

    public async Task GenerateEntryAsync(int projectId, CancellationToken cancellationToken = default)
    {
        var project = await _dbContext.Projects
            .Include(p => p.IndexEntry)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);

        if (project == null)
        {
            _logger.LogWarning("Cannot generate index entry: project {ProjectId} not found", projectId);
            return;
        }

        _logger.LogInformation("Generating index entry for project {ProjectId} ({ProjectName})",
            projectId, project.Name);

        // Get project documentation for context
        var projectContext = await _projectContextService.GetProjectContextAsync(projectId, cancellationToken);

        if (string.IsNullOrWhiteSpace(projectContext))
        {
            _logger.LogWarning("No documentation found for project {ProjectId}, using description", projectId);
            projectContext = $"Project: {project.Name}\nType: {project.Type}\nDescription: {project.Description}";
        }

        // Get the summary generation prompt
        var summaryPrompt = await _promptService.GetPromptAsync(PromptKeys.SummaryGeneration, cancellationToken);

        // Generate summary using LLM
        var messages = new List<ChatMessage>
        {
            new(ChatRole.User, $"Project documentation:\n\n{projectContext}")
        };

        var config = new ChatConfiguration
        {
            SystemPrompt = summaryPrompt,
            MaxTokens = 200,
            Temperature = 0.3
        };

        var summaryBuilder = new StringBuilder();

        try
        {
            await foreach (var chunk in _chatService.SendMessageStreamingAsync(messages, config, cancellationToken))
            {
                summaryBuilder.Append(chunk);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate summary for project {ProjectId}, using fallback", projectId);
            summaryBuilder.Clear();
            summaryBuilder.Append(project.Description);
        }

        var summary = summaryBuilder.ToString().Trim();

        if (string.IsNullOrWhiteSpace(summary))
        {
            summary = project.Description;
        }

        // Update or create index entry
        if (project.IndexEntry != null)
        {
            project.IndexEntry.Summary = summary;
            project.IndexEntry.GeneratedAt = DateTime.UtcNow;
        }
        else
        {
            project.IndexEntry = new ProjectIndexEntry
            {
                ProjectId = projectId,
                Summary = summary,
                GeneratedAt = DateTime.UtcNow
            };
            _dbContext.ProjectIndexEntries.Add(project.IndexEntry);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Index entry generated for project {ProjectId}: {SummaryLength} chars",
            projectId, summary.Length);
    }

    public async Task RegenerateIndexAsync(CancellationToken cancellationToken = default)
    {
        var liveProjects = await _dbContext.Projects
            .Where(p => p.Status == ProjectStatus.Live)
            .Select(p => p.Id)
            .ToListAsync(cancellationToken);

        _logger.LogInformation("Regenerating index entries for {Count} live projects", liveProjects.Count);

        foreach (var projectId in liveProjects)
        {
            await GenerateEntryAsync(projectId, cancellationToken);
        }
    }

    public async Task<IReadOnlyList<ProjectIndexItem>> GetProjectsAsync(CancellationToken cancellationToken = default)
    {
        var projects = await _dbContext.Projects
            .Include(p => p.IndexEntry)
            .Where(p => p.Status == ProjectStatus.Live)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);

        return projects.Select(p => new ProjectIndexItem(
            p.Id,
            p.Name,
            p.Type,
            p.IndexEntry?.Summary ?? p.Description,
            !string.IsNullOrEmpty(p.DemoPath)
        )).ToList();
    }

    public async Task<IReadOnlyList<ProjectIndexAdminItem>> GetAllEntriesAsync(CancellationToken cancellationToken = default)
    {
        var projects = await _dbContext.Projects
            .Include(p => p.IndexEntry)
            .OrderBy(p => p.Status)
            .ThenBy(p => p.Name)
            .ToListAsync(cancellationToken);

        return projects.Select(p => new ProjectIndexAdminItem(
            p.Id,
            p.Name,
            p.Type,
            p.Status.ToString(),
            p.IndexEntry?.Summary,
            p.IndexEntry?.GeneratedAt,
            p.IndexEntry != null
        )).ToList();
    }
}
