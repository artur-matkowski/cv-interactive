namespace CvInteractive.Web.Data.Entities;

/// <summary>
/// Type of project file.
/// </summary>
public enum ProjectFileType
{
    /// <summary>
    /// Demo asset file (HTML, CSS, JS, images, etc.).
    /// </summary>
    DemoAsset = 0,

    /// <summary>
    /// Demo documentation (DEMO.md).
    /// </summary>
    DemoDoc = 1,

    /// <summary>
    /// Technical documentation file.
    /// </summary>
    TechnicalDoc = 2,

    /// <summary>
    /// Project thumbnail image.
    /// </summary>
    Thumbnail = 3
}

/// <summary>
/// Status of a file during upload processing.
/// </summary>
public enum ProjectFileStatus
{
    /// <summary>
    /// File was accepted and extracted.
    /// </summary>
    Accepted = 0,

    /// <summary>
    /// File was rejected due to validation rules.
    /// </summary>
    Rejected = 1,

    /// <summary>
    /// File was skipped (e.g., blocked pattern).
    /// </summary>
    Skipped = 2
}

/// <summary>
/// Represents a file associated with a project (demo asset, doc, thumbnail).
/// </summary>
public class ProjectFile
{
    public int Id { get; set; }

    /// <summary>
    /// The project this file belongs to.
    /// </summary>
    public int ProjectId { get; set; }

    /// <summary>
    /// Relative path from project root (e.g., "demo/index.html", "docs/architecture.md").
    /// </summary>
    public string RelativePath { get; set; } = string.Empty;

    /// <summary>
    /// Just the file name (e.g., "index.html").
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// File extension including dot (e.g., ".html", ".md").
    /// </summary>
    public string Extension { get; set; } = string.Empty;

    /// <summary>
    /// Type of file (demo asset, doc, thumbnail).
    /// </summary>
    public ProjectFileType FileType { get; set; }

    /// <summary>
    /// Status of file during upload (accepted, rejected, skipped).
    /// </summary>
    public ProjectFileStatus Status { get; set; }

    /// <summary>
    /// Reason for rejection or skipping, if applicable.
    /// </summary>
    public string? StatusReason { get; set; }

    /// <summary>
    /// File size in bytes.
    /// </summary>
    public long SizeBytes { get; set; }

    /// <summary>
    /// Batch identifier for grouping files from same upload.
    /// </summary>
    public Guid UploadBatchId { get; set; }

    /// <summary>
    /// When the file was uploaded/created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Navigation property to the parent project.
    /// </summary>
    public Project Project { get; set; } = null!;
}
