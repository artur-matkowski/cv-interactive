namespace CvInteractive.Web.Services;

/// <summary>
/// Service for assembling project-specific context for LLM conversations.
/// </summary>
public interface IProjectContextService
{
    /// <summary>
    /// Loads all documentation for a project, formatted for LLM context.
    /// Documents are ordered by SortOrder (DEMO.md first, then technical docs).
    /// </summary>
    Task<string> GetProjectContextAsync(int projectId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Builds the complete context string including project docs, demo state, and global docs.
    /// </summary>
    Task<string> BuildFullContextAsync(
        int projectId,
        DemoState? currentDemoState = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the demo control instructions to include in the system prompt.
    /// </summary>
    string GetDemoControlInstructions();
}

/// <summary>
/// Represents the current state of a demo for context injection.
/// </summary>
public record DemoState(
    string CurrentUrl,
    string? LastUserAction = null,
    DateTime? LastActionTime = null,
    Dictionary<string, object>? CustomState = null);
