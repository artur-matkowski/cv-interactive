namespace CvInteractive.Web.Data.Entities;

/// <summary>
/// Represents a documentation file associated with a project.
/// </summary>
public class ProjectDoc
{
    public int Id { get; set; }

    /// <summary>
    /// The project this document belongs to.
    /// </summary>
    public int ProjectId { get; set; }

    /// <summary>
    /// The file name (e.g., "DEMO.md", "architecture.md").
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Display title extracted from the document or derived from filename.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Type of documentation.
    /// </summary>
    public DocType DocType { get; set; }

    /// <summary>
    /// File size in bytes.
    /// </summary>
    public long SizeBytes { get; set; }

    /// <summary>
    /// Sort order for context loading. DEMO.md should be 0, others follow.
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// When the document was created/uploaded.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Navigation property to the parent project.
    /// </summary>
    public Project Project { get; set; } = null!;
}
