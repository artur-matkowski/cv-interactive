using System.Text;
using System.Text.Json;
using CvInteractive.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Web.Services.Conversation;

/// <summary>
/// Builds phase-appropriate context for LLM conversations.
/// </summary>
public class PhasedContextBuilder : IPhasedContextBuilder
{
    private readonly AppDbContext _db;
    private readonly IProjectIndexService _indexService;
    private readonly IProjectContextService _projectContextService;
    private readonly IDocumentStorageService _globalDocs;
    private readonly ISystemPromptService _promptService;
    private readonly ILogger<PhasedContextBuilder> _logger;

    public PhasedContextBuilder(
        AppDbContext db,
        IProjectIndexService indexService,
        IProjectContextService projectContextService,
        IDocumentStorageService globalDocs,
        ISystemPromptService promptService,
        ILogger<PhasedContextBuilder> logger)
    {
        _db = db;
        _indexService = indexService;
        _projectContextService = projectContextService;
        _globalDocs = globalDocs;
        _promptService = promptService;
        _logger = logger;
    }

    public async Task<PhasedContext> BuildContextAsync(
        ConversationState state,
        DemoState? demoState = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "BuildContextAsync: Session={SessionId}, Phase={Phase}, ProjectId={ProjectId}",
            state.SessionId, state.CurrentPhase, state.SelectedProjectId);

        return state.CurrentPhase switch
        {
            ConversationPhase.Index => await BuildIndexContextAsync(state, cancellationToken),
            ConversationPhase.ProjectSelected or ConversationPhase.Exploring =>
                await BuildProjectContextAsync(state, demoState, cancellationToken),
            _ => throw new ArgumentOutOfRangeException(nameof(state.CurrentPhase))
        };
    }

    public string GetDemoControlInstructions() =>
        _promptService.GetDefaultPrompt(PromptKeys.DemoControl);

    private async Task<PhasedContext> BuildIndexContextAsync(
        ConversationState state,
        CancellationToken cancellationToken)
    {
        _logger.LogDebug("Building Index phase context for session {SessionId}", state.SessionId);

        var indexPhasePrompt = await _promptService.GetPromptAsync(PromptKeys.IndexPhase, cancellationToken);
        var indexContent = await _indexService.GetIndexContentAsync(cancellationToken);

        var contextBuilder = new StringBuilder();
        contextBuilder.AppendLine("## Important");
        contextBuilder.AppendLine("ONLY refer to projects listed below. Do NOT mention or invent any other projects.");
        contextBuilder.AppendLine();
        contextBuilder.AppendLine(indexContent);

        // Add previous conversation summary if rewinding from a project
        if (state.LastCheckpoint?.ConversationSummary != null)
        {
            contextBuilder.AppendLine();
            contextBuilder.AppendLine("## Previous Conversation Summary");
            contextBuilder.AppendLine(state.LastCheckpoint.ConversationSummary);
        }

        return new PhasedContext(
            indexPhasePrompt,
            contextBuilder.ToString(),
            ConversationPhase.Index);
    }

    private async Task<PhasedContext> BuildProjectContextAsync(
        ConversationState state,
        DemoState? demoState,
        CancellationToken cancellationToken)
    {
        if (!state.SelectedProjectId.HasValue)
        {
            _logger.LogWarning(
                "BuildProjectContext called without selected project for session {SessionId}",
                state.SessionId);
            return await BuildIndexContextAsync(state, cancellationToken);
        }

        var projectId = state.SelectedProjectId.Value;
        var project = await _db.Projects.FindAsync([projectId], cancellationToken);

        if (project == null)
        {
            _logger.LogWarning("Project {ProjectId} not found", projectId);
            return await BuildIndexContextAsync(state, cancellationToken);
        }

        _logger.LogDebug(
            "Building {Phase} context for session {SessionId}, project {ProjectId}",
            state.CurrentPhase, state.SessionId, projectId);

        // Load prompts from service
        var projectPhasePrompt = await _promptService.GetPromptAsync(PromptKeys.ProjectPhase, cancellationToken);
        var demoControlInstructions = await _promptService.GetPromptAsync(PromptKeys.DemoControl, cancellationToken);

        // Build system prompt with project name
        var systemPrompt = projectPhasePrompt
            .Replace("{ProjectName}", project.Name)
            .Replace("{DemoControlInstructions}", demoControlInstructions);

        // Build context documents
        var contextBuilder = new StringBuilder();

        // Add project index (for switching projects)
        var indexContent = await _indexService.GetIndexContentAsync(cancellationToken);
        contextBuilder.AppendLine("## Other Available Projects");
        contextBuilder.AppendLine(indexContent);
        contextBuilder.AppendLine();

        // Add full project documentation
        var projectDocs = await _projectContextService.GetProjectContextAsync(projectId, cancellationToken);
        if (!string.IsNullOrWhiteSpace(projectDocs))
        {
            contextBuilder.AppendLine("## Project Documentation");
            contextBuilder.AppendLine(projectDocs);
            contextBuilder.AppendLine();

            // Add reminder about valid actions
            contextBuilder.AppendLine("## Demo Action Reminder");
            contextBuilder.AppendLine("When using demo actions, ONLY use URLs and selectors from the 'Screen Map' and 'Interactive Elements' sections above.");
            contextBuilder.AppendLine("Do NOT invent URLs or selectors - this will cause errors.");
            contextBuilder.AppendLine();
        }

        // Add demo state if in Exploring phase
        if (state.CurrentPhase == ConversationPhase.Exploring && demoState != null)
        {
            contextBuilder.AppendLine("## Current Demo State");
            contextBuilder.AppendLine($"- Current URL: {demoState.CurrentUrl}");

            if (!string.IsNullOrEmpty(demoState.LastUserAction))
            {
                var timeSince = demoState.LastActionTime.HasValue
                    ? $" ({(int)(DateTime.UtcNow - demoState.LastActionTime.Value).TotalSeconds}s ago)"
                    : "";
                contextBuilder.AppendLine($"- Last user action: {demoState.LastUserAction}{timeSince}");
            }

            if (demoState.CustomState?.Count > 0)
            {
                contextBuilder.AppendLine($"- Custom state: {JsonSerializer.Serialize(demoState.CustomState)}");
            }

            contextBuilder.AppendLine();
        }

        // Add previous conversation summary if present
        if (state.LastCheckpoint?.ConversationSummary != null)
        {
            contextBuilder.AppendLine("## Previous Conversation Summary");
            contextBuilder.AppendLine(state.LastCheckpoint.ConversationSummary);
            contextBuilder.AppendLine();
        }

        // Add global context documents
        var globalDocs = await _globalDocs.GetAllDocumentsAsContextAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(globalDocs))
        {
            contextBuilder.AppendLine("## Global Context");
            contextBuilder.AppendLine(globalDocs);
        }

        return new PhasedContext(
            systemPrompt,
            contextBuilder.ToString(),
            state.CurrentPhase);
    }
}
