namespace CvInteractive.Web.Services.Conversation;

/// <summary>
/// Service for managing the project index used in the Index conversation phase.
/// </summary>
public interface IProjectIndexService
{
    /// <summary>
    /// Gets the formatted markdown content for all live projects.
    /// Used as context during the Index phase.
    /// </summary>
    Task<string> GetIndexContentAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates an index entry for a project using the LLM.
    /// Called when a project is created or its documentation changes.
    /// </summary>
    Task GenerateEntryAsync(int projectId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Regenerates index entries for all live projects.
    /// Useful for bulk updates or system initialization.
    /// </summary>
    Task RegenerateIndexAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the list of live projects with their summaries.
    /// </summary>
    Task<IReadOnlyList<ProjectIndexItem>> GetProjectsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all projects with their index entry status (for admin view).
    /// Includes all projects regardless of status.
    /// </summary>
    Task<IReadOnlyList<ProjectIndexAdminItem>> GetAllEntriesAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// A project item for the index display.
/// </summary>
public record ProjectIndexItem(
    int Id,
    string Name,
    string Type,
    string Summary,
    bool HasDemo);

/// <summary>
/// A project item with index entry details for admin view.
/// </summary>
public record ProjectIndexAdminItem(
    int Id,
    string Name,
    string Type,
    string Status,
    string? Summary,
    DateTime? GeneratedAt,
    bool HasIndexEntry);
