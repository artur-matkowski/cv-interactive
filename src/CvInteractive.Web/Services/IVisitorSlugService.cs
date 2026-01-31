using CvInteractive.Web.Data.Entities;

namespace CvInteractive.Web.Services;

/// <summary>
/// Service for managing visitor slugs with database persistence.
/// </summary>
public interface IVisitorSlugService : ISlugService
{
    /// <summary>
    /// Creates a new visitor slug.
    /// </summary>
    Task<VisitorSlug> CreateSlugAsync(CreateVisitorSlugRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a slug by its value.
    /// </summary>
    Task<VisitorSlug?> GetSlugAsync(string value, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a slug by its ID.
    /// </summary>
    Task<VisitorSlug?> GetSlugByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists all slugs, optionally filtered by project.
    /// </summary>
    Task<IReadOnlyList<VisitorSlug>> ListSlugsAsync(int? projectId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a slug's properties.
    /// </summary>
    Task<VisitorSlug> UpdateSlugAsync(int id, UpdateVisitorSlugRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a slug.
    /// </summary>
    Task DeleteSlugAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Resets usage count for a slug.
    /// </summary>
    Task<VisitorSlug> ResetUsageAsync(int id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Request to create a new visitor slug.
/// </summary>
public record CreateVisitorSlugRequest(
    string Value,
    int EntryLimit,
    int? ProjectId = null,
    string? Label = null,
    DateTime? ExpiresAt = null);

/// <summary>
/// Request to update a visitor slug.
/// </summary>
public record UpdateVisitorSlugRequest(
    int? EntryLimit = null,
    bool? IsActive = null,
    string? Label = null,
    DateTime? ExpiresAt = null);
