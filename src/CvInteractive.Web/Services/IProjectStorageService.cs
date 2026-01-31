using CvInteractive.Web.Data.Entities;

namespace CvInteractive.Web.Services;

/// <summary>
/// Information about a processed file during upload.
/// </summary>
public record ProcessedFileInfo(
    string RelativePath,
    string FileName,
    long SizeBytes,
    ProjectFileStatus Status,
    string? StatusReason);

/// <summary>
/// Service for managing project storage including demos, thumbnails, and documentation.
/// </summary>
public interface IProjectStorageService
{
    /// <summary>
    /// Creates a new project with basic metadata.
    /// </summary>
    Task<Project> CreateProjectAsync(CreateProjectRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a project by its ID.
    /// </summary>
    Task<Project?> GetProjectByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists all projects with optional status filter.
    /// </summary>
    Task<IReadOnlyList<Project>> ListProjectsAsync(ProjectStatus? statusFilter = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates project metadata.
    /// </summary>
    Task<Project> UpdateProjectAsync(int projectId, UpdateProjectRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads and extracts a demo ZIP file for a project.
    /// </summary>
    Task<DemoUploadResult> UploadDemoAsync(int projectId, Stream zipContent, CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads a thumbnail image for a project.
    /// </summary>
    Task<string> UploadThumbnailAsync(int projectId, string fileName, Stream content, CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads documentation files (ZIP) for a project.
    /// </summary>
    Task<DocsUploadResult> UploadDocsAsync(int projectId, Stream zipContent, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads a documentation file's content.
    /// </summary>
    Task<string> ReadDocContentAsync(int projectId, string fileName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a project and all its associated files.
    /// </summary>
    Task DeleteProjectAsync(int projectId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the status of a project.
    /// </summary>
    Task<Project> SetProjectStatusAsync(int projectId, ProjectStatus status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the absolute file system path to a project's demo directory.
    /// </summary>
    string GetDemoPath(int projectId);

    /// <summary>
    /// Validates a demo ZIP archive without extracting it.
    /// </summary>
    DemoValidationResult ValidateDemoZip(Stream zipContent);

    /// <summary>
    /// Gets all project files with optional type filter.
    /// </summary>
    Task<IReadOnlyList<ProjectFile>> GetProjectFilesAsync(int projectId, ProjectFileType? filter = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a specific project file.
    /// </summary>
    Task DeleteFileAsync(int projectId, int fileId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Request to create a new project.
/// </summary>
public record CreateProjectRequest(
    string Name,
    string Description,
    string Type);

/// <summary>
/// Request to update project metadata.
/// </summary>
public record UpdateProjectRequest(
    string? Name = null,
    string? Description = null,
    string? Type = null);

/// <summary>
/// Result of a demo upload operation.
/// </summary>
public record DemoUploadResult(
    bool Success,
    int Version,
    long SizeBytes,
    int FileCount,
    Guid UploadBatchId = default,
    int AcceptedCount = 0,
    int RejectedCount = 0,
    int SkippedCount = 0,
    IReadOnlyList<ProcessedFileInfo>? ProcessedFiles = null,
    string? ErrorMessage = null);

/// <summary>
/// Result of a documentation upload operation.
/// </summary>
public record DocsUploadResult(
    bool Success,
    int FileCount,
    IReadOnlyList<string> FileNames,
    Guid UploadBatchId = default,
    int AcceptedCount = 0,
    int RejectedCount = 0,
    int SkippedCount = 0,
    IReadOnlyList<ProcessedFileInfo>? ProcessedFiles = null,
    string? ErrorMessage = null);

/// <summary>
/// Result of validating a demo ZIP file.
/// </summary>
public record DemoValidationResult(
    bool IsValid,
    IReadOnlyList<string> Errors,
    IReadOnlyList<string> Files,
    long TotalSizeBytes,
    string? RootPrefix = null);

/// <summary>
/// Exception thrown when project storage operations fail.
/// </summary>
public class ProjectStorageException : Exception
{
    public ProjectStorageException(string message) : base(message) { }
    public ProjectStorageException(string message, Exception inner) : base(message, inner) { }
}
