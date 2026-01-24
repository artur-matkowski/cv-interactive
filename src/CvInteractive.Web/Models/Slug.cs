namespace CvInteractive.Web.Models;

/// <summary>
/// Represents a tracking slug for portfolio access.
/// </summary>
public class Slug
{
    public required string Value { get; init; }
    public required int EntryLimit { get; init; }
    public int EntriesUsed { get; set; }
    public DateTime? FirstOpenedAt { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public int EntriesRemaining => Math.Max(0, EntryLimit - EntriesUsed);
    public bool IsExhausted => EntriesRemaining <= 0;
}

/// <summary>
/// Represents a project in the portfolio.
/// </summary>
public class Project
{
    public required string Id { get; init; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public string? ThumbnailPath { get; set; }
    public string? DemoPackagePath { get; set; }
    public string? ProjectDocsPath { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public bool HasDemo => !string.IsNullOrEmpty(DemoPackagePath);
}

/// <summary>
/// Represents a visitor session.
/// </summary>
public class VisitorSession
{
    public required string Id { get; init; }
    public required string SlugValue { get; init; }
    public DateTime StartedAt { get; init; } = DateTime.UtcNow;
    public int TokensUsed { get; set; }
}
