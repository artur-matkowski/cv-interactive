namespace CvInteractive.Web.Data.Entities;

/// <summary>
/// Represents a portfolio project with associated demo and documentation.
/// </summary>
public class Project
{
    public int Id { get; set; }

    /// <summary>
    /// Display name of the project.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Brief description of the project.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Type of project (e.g., "Web App", "CLI Tool", "Mobile App").
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Current status of the project.
    /// </summary>
    public ProjectStatus Status { get; set; } = ProjectStatus.Draft;

    /// <summary>
    /// Path to the project thumbnail image relative to project storage.
    /// </summary>
    public string? ThumbnailPath { get; set; }

    /// <summary>
    /// Path to the demo directory relative to project storage.
    /// </summary>
    public string? DemoPath { get; set; }

    /// <summary>
    /// Version number of the demo, incremented on each upload.
    /// </summary>
    public int DemoVersion { get; set; }

    /// <summary>
    /// Total size of the demo files in bytes.
    /// </summary>
    public long DemoSizeBytes { get; set; }

    /// <summary>
    /// When the project was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When the project was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When the project was published (set to Live status).
    /// </summary>
    public DateTime? PublishedAt { get; set; }

    /// <summary>
    /// Documentation files associated with this project.
    /// </summary>
    public ICollection<ProjectDoc> Documents { get; set; } = new List<ProjectDoc>();

    /// <summary>
    /// Visitor slugs associated with this project.
    /// </summary>
    public ICollection<VisitorSlug> VisitorSlugs { get; set; } = new List<VisitorSlug>();

    /// <summary>
    /// LLM-generated index entry for this project.
    /// </summary>
    public ProjectIndexEntry? IndexEntry { get; set; }

    /// <summary>
    /// All files associated with this project (demo assets, docs, thumbnail).
    /// </summary>
    public ICollection<ProjectFile> Files { get; set; } = new List<ProjectFile>();
}
