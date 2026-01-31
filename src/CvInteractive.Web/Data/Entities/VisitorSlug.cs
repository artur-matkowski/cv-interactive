namespace CvInteractive.Web.Data.Entities;

/// <summary>
/// Represents a visitor access slug with entry limits and expiration.
/// </summary>
public class VisitorSlug
{
    public int Id { get; set; }

    /// <summary>
    /// The project this slug provides access to. Null for global/demo slugs.
    /// </summary>
    public int? ProjectId { get; set; }

    /// <summary>
    /// The unique slug value used in URLs.
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// Maximum number of entries allowed for this slug.
    /// </summary>
    public int EntryLimit { get; set; }

    /// <summary>
    /// Number of entries that have been used.
    /// </summary>
    public int EntriesUsed { get; set; }

    /// <summary>
    /// Whether the slug is currently active and can be used.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Optional label for identifying the slug purpose (e.g., "LinkedIn", "Email Campaign").
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// When the slug was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When the slug expires. Null means no expiration.
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// Navigation property to the associated project.
    /// </summary>
    public Project? Project { get; set; }

    /// <summary>
    /// Calculated property: remaining entries.
    /// </summary>
    public int EntriesRemaining => Math.Max(0, EntryLimit - EntriesUsed);

    /// <summary>
    /// Calculated property: whether all entries have been used.
    /// </summary>
    public bool IsExhausted => EntriesRemaining <= 0;

    /// <summary>
    /// Calculated property: whether the slug has expired.
    /// </summary>
    public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;

    /// <summary>
    /// Calculated property: whether the slug is valid for use.
    /// </summary>
    public bool IsValidForUse => IsActive && !IsExhausted && !IsExpired;
}
