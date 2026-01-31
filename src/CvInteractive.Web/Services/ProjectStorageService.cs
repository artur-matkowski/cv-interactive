using System.IO.Compression;
using CvInteractive.Web.Data;
using CvInteractive.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CvInteractive.Web.Services;

/// <summary>
/// Settings for project storage.
/// </summary>
public class ProjectStorageSettings
{
    public const string SectionName = "ProjectStorage";

    /// <summary>
    /// Base path for storing projects. Defaults to ./data/projects.
    /// </summary>
    public string BasePath { get; set; } = "./data/projects";

    /// <summary>
    /// Maximum demo ZIP size in bytes (default 50MB).
    /// </summary>
    public long MaxDemoSizeBytes { get; set; } = 50 * 1024 * 1024;

    /// <summary>
    /// Maximum thumbnail size in bytes (default 2MB).
    /// </summary>
    public long MaxThumbnailSizeBytes { get; set; } = 2 * 1024 * 1024;

    /// <summary>
    /// Maximum docs ZIP size in bytes (default 10MB).
    /// </summary>
    public long MaxDocsSizeBytes { get; set; } = 10 * 1024 * 1024;

    /// <summary>
    /// Allowed extensions for demo files.
    /// </summary>
    public string[] AllowedDemoExtensions { get; set; } =
        [".html", ".css", ".js", ".png", ".jpg", ".jpeg", ".gif", ".webp", ".mp4", ".webm", ".woff2", ".json", ".svg", ".md"];

    /// <summary>
    /// Allowed extensions for thumbnail files.
    /// </summary>
    public string[] AllowedThumbnailExtensions { get; set; } = [".png", ".jpg", ".jpeg", ".webp"];

    /// <summary>
    /// Allowed extensions for documentation files.
    /// </summary>
    public string[] AllowedDocsExtensions { get; set; } = [".md", ".txt"];

    /// <summary>
    /// Patterns to ignore in uploaded ZIPs.
    /// </summary>
    public string[] BlockedPatterns { get; set; } =
        ["__MACOSX", ".DS_Store", "node_modules", ".git", "Thumbs.db", ".idea", ".vscode"];
}

/// <summary>
/// File-based project storage service with database tracking.
/// </summary>
public class ProjectStorageService : IProjectStorageService
{
    private readonly AppDbContext _db;
    private readonly ProjectStorageSettings _settings;
    private readonly ILogger<ProjectStorageService> _logger;
    private readonly string _projectsPath;

    public ProjectStorageService(
        AppDbContext db,
        IOptions<ProjectStorageSettings> settings,
        ILogger<ProjectStorageService> logger)
    {
        _db = db;
        _settings = settings.Value;
        _logger = logger;

        _projectsPath = Path.GetFullPath(_settings.BasePath);

        if (!Directory.Exists(_projectsPath))
        {
            Directory.CreateDirectory(_projectsPath);
            _logger.LogInformation("Created projects directory: {Path}", _projectsPath);
        }
    }

    public async Task<Project> CreateProjectAsync(CreateProjectRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Creating project: {Name}", request.Name);

        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            Type = request.Type,
            Status = ProjectStatus.Draft,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Save to DB first to get ID
        _db.Projects.Add(project);
        await _db.SaveChangesAsync(cancellationToken);

        // Create project directory structure using ID
        var projectPath = GetProjectPath(project.Id);
        Directory.CreateDirectory(projectPath);
        Directory.CreateDirectory(Path.Combine(projectPath, "demo"));
        Directory.CreateDirectory(Path.Combine(projectPath, "docs"));

        _logger.LogInformation("Project created: {Name} (ID: {Id})", project.Name, project.Id);

        return project;
    }

    public async Task<Project?> GetProjectByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.Projects
            .Include(p => p.Documents)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Project>> ListProjectsAsync(ProjectStatus? statusFilter = null, CancellationToken cancellationToken = default)
    {
        var query = _db.Projects.Include(p => p.Documents).AsQueryable();

        if (statusFilter.HasValue)
        {
            query = query.Where(p => p.Status == statusFilter.Value);
        }

        return await query.OrderBy(p => p.Name).ToListAsync(cancellationToken);
    }

    public async Task<Project> UpdateProjectAsync(int projectId, UpdateProjectRequest request, CancellationToken cancellationToken = default)
    {
        var project = await _db.Projects.FindAsync([projectId], cancellationToken)
            ?? throw new ProjectStorageException($"Project with ID {projectId} not found");

        if (request.Name != null) project.Name = request.Name;
        if (request.Description != null) project.Description = request.Description;
        if (request.Type != null) project.Type = request.Type;

        project.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Project updated: {Name} (ID: {Id})", project.Name, project.Id);

        return project;
    }

    public DemoValidationResult ValidateDemoZip(Stream zipContent)
    {
        var errors = new List<string>();
        var files = new List<string>();
        long totalSize = 0;
        string? detectedRootPrefix = null;

        try
        {
            _logger.LogDebug("Validating ZIP: stream length={Length}, position={Position}",
                zipContent.Length, zipContent.Position);

            using var archive = new ZipArchive(zipContent, ZipArchiveMode.Read, leaveOpen: true);

            bool hasIndexHtml = false;
            _logger.LogDebug("ZIP contains {Count} entries", archive.Entries.Count);

            // First pass: detect if there's a common root directory and find index.html
            foreach (var entry in archive.Entries)
            {
                if (string.IsNullOrEmpty(entry.Name))
                    continue;

                var entryPath = entry.FullName;

                // Check for index.html at root
                if (entry.FullName.Equals("index.html", StringComparison.OrdinalIgnoreCase))
                {
                    hasIndexHtml = true;
                    detectedRootPrefix = "";
                    _logger.LogDebug("Found index.html at root");
                    break;
                }

                // Check for index.html in a top-level directory (e.g., demo/index.html)
                if (entry.Name.Equals("index.html", StringComparison.OrdinalIgnoreCase))
                {
                    var pathParts = entryPath.Split('/');
                    if (pathParts.Length == 2) // e.g., ["demo", "index.html"]
                    {
                        hasIndexHtml = true;
                        detectedRootPrefix = pathParts[0] + "/";
                        _logger.LogDebug("Found index.html in subdirectory: {Prefix}", detectedRootPrefix);
                        break;
                    }
                }
            }

            // Second pass: validate all files
            foreach (var entry in archive.Entries)
            {
                // Skip directories
                if (string.IsNullOrEmpty(entry.Name))
                    continue;

                var entryPath = entry.FullName;

                // Check for blocked patterns
                if (_settings.BlockedPatterns.Any(p => entryPath.Contains(p, StringComparison.OrdinalIgnoreCase)))
                {
                    _logger.LogDebug("Skipping blocked pattern: {Path}", entryPath);
                    continue;
                }

                // Check for path traversal
                if (entryPath.Contains(".."))
                {
                    errors.Add($"Path traversal detected: {entryPath}");
                    continue;
                }

                // Check extension
                var extension = Path.GetExtension(entry.Name).ToLowerInvariant();
                if (!_settings.AllowedDemoExtensions.Contains(extension))
                {
                    errors.Add($"Invalid file extension: {entryPath}");
                    continue;
                }

                files.Add(entryPath);
                totalSize += entry.Length;
            }

            _logger.LogDebug("Validation complete: hasIndexHtml={HasIndex}, rootPrefix={Prefix}, files={FileCount}, errors={ErrorCount}",
                hasIndexHtml, detectedRootPrefix ?? "(none)", files.Count, errors.Count);

            if (!hasIndexHtml)
            {
                _logger.LogWarning("Missing index.html. Files found: {Files}",
                    string.Join(", ", files.Take(10)));
                errors.Add("Missing required index.html at root of ZIP (or in a single top-level directory like 'demo/')");
            }

            if (totalSize > _settings.MaxDemoSizeBytes)
            {
                errors.Add($"Total size ({totalSize / 1024 / 1024}MB) exceeds limit ({_settings.MaxDemoSizeBytes / 1024 / 1024}MB)");
            }

            // Reset stream position for potential extraction
            if (zipContent.CanSeek)
            {
                zipContent.Position = 0;
            }
        }
        catch (InvalidDataException ex)
        {
            errors.Add($"Invalid ZIP file: {ex.Message}");
        }

        return new DemoValidationResult(
            IsValid: errors.Count == 0,
            Errors: errors,
            Files: files,
            TotalSizeBytes: totalSize,
            RootPrefix: detectedRootPrefix);
    }

    public async Task<DemoUploadResult> UploadDemoAsync(int projectId, Stream zipContent, CancellationToken cancellationToken = default)
    {
        var project = await _db.Projects.FindAsync([projectId], cancellationToken)
            ?? throw new ProjectStorageException($"Project with ID {projectId} not found");

        _logger.LogInformation("Uploading demo for project ID: {Id}, stream type: {Type}",
            project.Id, zipContent.GetType().Name);

        var uploadBatchId = Guid.NewGuid();
        var processedFiles = new List<ProcessedFileInfo>();

        // Copy to MemoryStream to support synchronous reads required by ZipArchive
        // (Blazor's BrowserFileStream only supports async reads)
        using var memoryStream = new MemoryStream();
        await zipContent.CopyToAsync(memoryStream, cancellationToken);
        memoryStream.Position = 0;

        _logger.LogInformation("Copied to memory stream: {Bytes} bytes", memoryStream.Length);

        // Validate ZIP
        var validation = ValidateDemoZip(memoryStream);
        if (!validation.IsValid)
        {
            return new DemoUploadResult(
                Success: false,
                Version: project.DemoVersion,
                SizeBytes: 0,
                FileCount: 0,
                ErrorMessage: string.Join("; ", validation.Errors));
        }

        var projectPath = GetProjectPath(project.Id);
        var demoPath = Path.Combine(projectPath, "demo");
        var tempPath = Path.Combine(projectPath, $"demo_temp_{Guid.NewGuid():N}");

        try
        {
            // Ensure project directory exists (may not exist if created before this change)
            Directory.CreateDirectory(projectPath);

            // Extract to temp directory
            Directory.CreateDirectory(tempPath);

            // Remove old ProjectFile records for demo assets
            var oldDemoFiles = await _db.ProjectFiles
                .Where(f => f.ProjectId == projectId &&
                    (f.FileType == ProjectFileType.DemoAsset || f.FileType == ProjectFileType.DemoDoc))
                .ToListAsync(cancellationToken);
            _db.ProjectFiles.RemoveRange(oldDemoFiles);

            using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Read))
            {
                foreach (var entry in archive.Entries)
                {
                    // Skip directories
                    if (string.IsNullOrEmpty(entry.Name))
                        continue;

                    var entryPath = entry.FullName;
                    var extension = Path.GetExtension(entry.Name).ToLowerInvariant();

                    // Check for blocked patterns
                    if (_settings.BlockedPatterns.Any(p => entryPath.Contains(p, StringComparison.OrdinalIgnoreCase)))
                    {
                        var blockedPattern = _settings.BlockedPatterns.First(p =>
                            entryPath.Contains(p, StringComparison.OrdinalIgnoreCase));

                        processedFiles.Add(new ProcessedFileInfo(
                            $"demo/{entryPath}", entry.Name, entry.Length,
                            ProjectFileStatus.Skipped, $"Blocked pattern: {blockedPattern}"));

                        _db.ProjectFiles.Add(new ProjectFile
                        {
                            ProjectId = projectId,
                            RelativePath = $"demo/{entryPath}",
                            FileName = entry.Name,
                            Extension = extension,
                            FileType = ProjectFileType.DemoAsset,
                            Status = ProjectFileStatus.Skipped,
                            StatusReason = $"Blocked pattern: {blockedPattern}",
                            SizeBytes = entry.Length,
                            UploadBatchId = uploadBatchId,
                            CreatedAt = DateTime.UtcNow
                        });
                        continue;
                    }

                    // Check for path traversal
                    if (entryPath.Contains(".."))
                    {
                        processedFiles.Add(new ProcessedFileInfo(
                            $"demo/{entryPath}", entry.Name, entry.Length,
                            ProjectFileStatus.Rejected, "Path traversal detected"));

                        _db.ProjectFiles.Add(new ProjectFile
                        {
                            ProjectId = projectId,
                            RelativePath = $"demo/{entryPath}",
                            FileName = entry.Name,
                            Extension = extension,
                            FileType = ProjectFileType.DemoAsset,
                            Status = ProjectFileStatus.Rejected,
                            StatusReason = "Path traversal detected",
                            SizeBytes = entry.Length,
                            UploadBatchId = uploadBatchId,
                            CreatedAt = DateTime.UtcNow
                        });
                        continue;
                    }

                    // Check extension
                    if (!_settings.AllowedDemoExtensions.Contains(extension))
                    {
                        processedFiles.Add(new ProcessedFileInfo(
                            $"demo/{entryPath}", entry.Name, entry.Length,
                            ProjectFileStatus.Rejected, $"Extension not allowed: {extension}"));

                        _db.ProjectFiles.Add(new ProjectFile
                        {
                            ProjectId = projectId,
                            RelativePath = $"demo/{entryPath}",
                            FileName = entry.Name,
                            Extension = extension,
                            FileType = ProjectFileType.DemoAsset,
                            Status = ProjectFileStatus.Rejected,
                            StatusReason = $"Extension not allowed: {extension}",
                            SizeBytes = entry.Length,
                            UploadBatchId = uploadBatchId,
                            CreatedAt = DateTime.UtcNow
                        });
                        continue;
                    }

                    // Extract the file
                    var destinationPath = Path.Combine(tempPath, entry.FullName);
                    var destinationDir = Path.GetDirectoryName(destinationPath)!;

                    if (!Directory.Exists(destinationDir))
                    {
                        Directory.CreateDirectory(destinationDir);
                    }

                    entry.ExtractToFile(destinationPath, overwrite: true);

                    // Determine file type (DEMO.md is special)
                    var isDemoMd = entry.Name.Equals("DEMO.md", StringComparison.OrdinalIgnoreCase);
                    var fileType = isDemoMd ? ProjectFileType.DemoDoc : ProjectFileType.DemoAsset;

                    processedFiles.Add(new ProcessedFileInfo(
                        $"demo/{entryPath}", entry.Name, entry.Length,
                        ProjectFileStatus.Accepted, null));

                    _db.ProjectFiles.Add(new ProjectFile
                    {
                        ProjectId = projectId,
                        RelativePath = $"demo/{entryPath}",
                        FileName = entry.Name,
                        Extension = extension,
                        FileType = fileType,
                        Status = ProjectFileStatus.Accepted,
                        StatusReason = null,
                        SizeBytes = entry.Length,
                        UploadBatchId = uploadBatchId,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            // Atomic swap: delete old, move new
            if (Directory.Exists(demoPath))
            {
                Directory.Delete(demoPath, recursive: true);
            }

            Directory.Move(tempPath, demoPath);

            // Update database
            project.DemoPath = $"projects/{project.Id}/demo";
            project.DemoVersion++;
            project.DemoSizeBytes = validation.TotalSizeBytes;
            project.UpdatedAt = DateTime.UtcNow;

            // Handle DEMO.md as a document (maintain ProjectDoc for backward compatibility)
            var demoMdPath = Path.Combine(demoPath, "DEMO.md");
            if (File.Exists(demoMdPath))
            {
                var existingDemoDoc = await _db.ProjectDocs
                    .FirstOrDefaultAsync(d => d.ProjectId == projectId && d.FileName == "DEMO.md", cancellationToken);

                if (existingDemoDoc != null)
                {
                    existingDemoDoc.SizeBytes = new FileInfo(demoMdPath).Length;
                    existingDemoDoc.CreatedAt = DateTime.UtcNow;
                }
                else
                {
                    _db.ProjectDocs.Add(new ProjectDoc
                    {
                        ProjectId = projectId,
                        FileName = "DEMO.md",
                        Title = "Demo Guide",
                        DocType = DocType.Demo,
                        SizeBytes = new FileInfo(demoMdPath).Length,
                        SortOrder = 0,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            await _db.SaveChangesAsync(cancellationToken);

            var acceptedCount = processedFiles.Count(f => f.Status == ProjectFileStatus.Accepted);
            var rejectedCount = processedFiles.Count(f => f.Status == ProjectFileStatus.Rejected);
            var skippedCount = processedFiles.Count(f => f.Status == ProjectFileStatus.Skipped);

            _logger.LogInformation(
                "Demo uploaded for project {Id}: v{Version}, {FileCount} files ({Accepted} accepted, {Rejected} rejected, {Skipped} skipped), {Size}KB",
                project.Id, project.DemoVersion, processedFiles.Count, acceptedCount, rejectedCount, skippedCount, validation.TotalSizeBytes / 1024);

            return new DemoUploadResult(
                Success: true,
                Version: project.DemoVersion,
                SizeBytes: validation.TotalSizeBytes,
                FileCount: acceptedCount,
                UploadBatchId: uploadBatchId,
                AcceptedCount: acceptedCount,
                RejectedCount: rejectedCount,
                SkippedCount: skippedCount,
                ProcessedFiles: processedFiles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upload demo for project {Id}", project.Id);

            // Cleanup temp directory on failure
            if (Directory.Exists(tempPath))
            {
                try { Directory.Delete(tempPath, recursive: true); } catch { }
            }

            throw new ProjectStorageException("Failed to upload demo", ex);
        }
    }

    public async Task<string> UploadThumbnailAsync(int projectId, string fileName, Stream content, CancellationToken cancellationToken = default)
    {
        var project = await _db.Projects.FindAsync([projectId], cancellationToken)
            ?? throw new ProjectStorageException($"Project with ID {projectId} not found");

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!_settings.AllowedThumbnailExtensions.Contains(extension))
        {
            throw new ProjectStorageException($"Invalid thumbnail extension: {extension}");
        }

        var projectPath = GetProjectPath(project.Id);
        var thumbnailName = $"thumbnail{extension}";
        var thumbnailPath = Path.Combine(projectPath, thumbnailName);
        var uploadBatchId = Guid.NewGuid();

        // Ensure project directory exists
        Directory.CreateDirectory(projectPath);

        // Delete existing thumbnail if different extension
        if (project.ThumbnailPath != null)
        {
            var oldPath = Path.Combine(_projectsPath, project.ThumbnailPath);
            if (File.Exists(oldPath) && oldPath != thumbnailPath)
            {
                File.Delete(oldPath);
            }
        }

        // Remove old thumbnail ProjectFile record
        var oldThumbnailFile = await _db.ProjectFiles
            .FirstOrDefaultAsync(f => f.ProjectId == projectId && f.FileType == ProjectFileType.Thumbnail, cancellationToken);
        if (oldThumbnailFile != null)
        {
            _db.ProjectFiles.Remove(oldThumbnailFile);
        }

        // Write new thumbnail
        long totalBytes = 0;
        using (var fileStream = new FileStream(thumbnailPath, FileMode.Create))
        {
            var buffer = new byte[8192];
            int bytesRead;

            while ((bytesRead = await content.ReadAsync(buffer, cancellationToken)) > 0)
            {
                totalBytes += bytesRead;
                if (totalBytes > _settings.MaxThumbnailSizeBytes)
                {
                    fileStream.Close();
                    File.Delete(thumbnailPath);
                    throw new ProjectStorageException($"Thumbnail exceeds maximum size of {_settings.MaxThumbnailSizeBytes / 1024}KB");
                }

                await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
            }
        }

        // Create ProjectFile record for thumbnail
        _db.ProjectFiles.Add(new ProjectFile
        {
            ProjectId = projectId,
            RelativePath = thumbnailName,
            FileName = thumbnailName,
            Extension = extension,
            FileType = ProjectFileType.Thumbnail,
            Status = ProjectFileStatus.Accepted,
            StatusReason = null,
            SizeBytes = totalBytes,
            UploadBatchId = uploadBatchId,
            CreatedAt = DateTime.UtcNow
        });

        project.ThumbnailPath = $"projects/{project.Id}/{thumbnailName}";
        project.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Thumbnail uploaded for project {Id}", project.Id);

        return project.ThumbnailPath;
    }

    public async Task<DocsUploadResult> UploadDocsAsync(int projectId, Stream zipContent, CancellationToken cancellationToken = default)
    {
        var project = await _db.Projects.FindAsync([projectId], cancellationToken)
            ?? throw new ProjectStorageException($"Project with ID {projectId} not found");

        var uploadBatchId = Guid.NewGuid();
        var processedFiles = new List<ProcessedFileInfo>();
        var uploadedFiles = new List<string>();

        var projectPath = GetProjectPath(project.Id);
        var docsPath = Path.Combine(projectPath, "docs");

        // Copy to MemoryStream to support synchronous reads required by ZipArchive
        // (Blazor's BrowserFileStream only supports async reads)
        using var memoryStream = new MemoryStream();
        await zipContent.CopyToAsync(memoryStream, cancellationToken);
        memoryStream.Position = 0;

        try
        {
            // Ensure project directory exists
            Directory.CreateDirectory(projectPath);

            using var archive = new ZipArchive(memoryStream, ZipArchiveMode.Read);

            // Remove existing technical docs (keep DEMO.md which is in demo/)
            var existingDocs = await _db.ProjectDocs
                .Where(d => d.ProjectId == projectId && d.DocType == DocType.Technical)
                .ToListAsync(cancellationToken);

            _db.ProjectDocs.RemoveRange(existingDocs);

            // Remove old ProjectFile records for technical docs
            var oldDocFiles = await _db.ProjectFiles
                .Where(f => f.ProjectId == projectId && f.FileType == ProjectFileType.TechnicalDoc)
                .ToListAsync(cancellationToken);
            _db.ProjectFiles.RemoveRange(oldDocFiles);

            if (Directory.Exists(docsPath))
            {
                Directory.Delete(docsPath, recursive: true);
            }
            Directory.CreateDirectory(docsPath);

            int sortOrder = 1; // Start at 1, DEMO.md is 0

            foreach (var entry in archive.Entries)
            {
                if (string.IsNullOrEmpty(entry.Name))
                    continue;

                var entryPath = entry.FullName;
                var extension = Path.GetExtension(entry.Name).ToLowerInvariant();

                // Check for blocked patterns
                if (_settings.BlockedPatterns.Any(p => entryPath.Contains(p, StringComparison.OrdinalIgnoreCase)))
                {
                    var blockedPattern = _settings.BlockedPatterns.First(p =>
                        entryPath.Contains(p, StringComparison.OrdinalIgnoreCase));

                    processedFiles.Add(new ProcessedFileInfo(
                        $"docs/{entry.Name}", entry.Name, entry.Length,
                        ProjectFileStatus.Skipped, $"Blocked pattern: {blockedPattern}"));

                    _db.ProjectFiles.Add(new ProjectFile
                    {
                        ProjectId = projectId,
                        RelativePath = $"docs/{entry.Name}",
                        FileName = entry.Name,
                        Extension = extension,
                        FileType = ProjectFileType.TechnicalDoc,
                        Status = ProjectFileStatus.Skipped,
                        StatusReason = $"Blocked pattern: {blockedPattern}",
                        SizeBytes = entry.Length,
                        UploadBatchId = uploadBatchId,
                        CreatedAt = DateTime.UtcNow
                    });
                    continue;
                }

                // Check extension
                if (!_settings.AllowedDocsExtensions.Contains(extension))
                {
                    processedFiles.Add(new ProcessedFileInfo(
                        $"docs/{entry.Name}", entry.Name, entry.Length,
                        ProjectFileStatus.Rejected, $"Extension not allowed: {extension}"));

                    _db.ProjectFiles.Add(new ProjectFile
                    {
                        ProjectId = projectId,
                        RelativePath = $"docs/{entry.Name}",
                        FileName = entry.Name,
                        Extension = extension,
                        FileType = ProjectFileType.TechnicalDoc,
                        Status = ProjectFileStatus.Rejected,
                        StatusReason = $"Extension not allowed: {extension}",
                        SizeBytes = entry.Length,
                        UploadBatchId = uploadBatchId,
                        CreatedAt = DateTime.UtcNow
                    });
                    continue;
                }

                var destPath = Path.Combine(docsPath, entry.Name);
                entry.ExtractToFile(destPath, overwrite: true);

                var title = Path.GetFileNameWithoutExtension(entry.Name)
                    .Replace("-", " ")
                    .Replace("_", " ");
                title = char.ToUpper(title[0]) + title[1..];

                _db.ProjectDocs.Add(new ProjectDoc
                {
                    ProjectId = projectId,
                    FileName = entry.Name,
                    Title = title,
                    DocType = DocType.Technical,
                    SizeBytes = entry.Length,
                    SortOrder = sortOrder++,
                    CreatedAt = DateTime.UtcNow
                });

                processedFiles.Add(new ProcessedFileInfo(
                    $"docs/{entry.Name}", entry.Name, entry.Length,
                    ProjectFileStatus.Accepted, null));

                _db.ProjectFiles.Add(new ProjectFile
                {
                    ProjectId = projectId,
                    RelativePath = $"docs/{entry.Name}",
                    FileName = entry.Name,
                    Extension = extension,
                    FileType = ProjectFileType.TechnicalDoc,
                    Status = ProjectFileStatus.Accepted,
                    StatusReason = null,
                    SizeBytes = entry.Length,
                    UploadBatchId = uploadBatchId,
                    CreatedAt = DateTime.UtcNow
                });

                uploadedFiles.Add(entry.Name);
            }

            project.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);

            var acceptedCount = processedFiles.Count(f => f.Status == ProjectFileStatus.Accepted);
            var rejectedCount = processedFiles.Count(f => f.Status == ProjectFileStatus.Rejected);
            var skippedCount = processedFiles.Count(f => f.Status == ProjectFileStatus.Skipped);

            _logger.LogInformation(
                "Docs uploaded for project {Id}: {FileCount} files ({Accepted} accepted, {Rejected} rejected, {Skipped} skipped)",
                project.Id, processedFiles.Count, acceptedCount, rejectedCount, skippedCount);

            return new DocsUploadResult(
                Success: true,
                FileCount: acceptedCount,
                FileNames: uploadedFiles,
                UploadBatchId: uploadBatchId,
                AcceptedCount: acceptedCount,
                RejectedCount: rejectedCount,
                SkippedCount: skippedCount,
                ProcessedFiles: processedFiles,
                ErrorMessage: rejectedCount > 0 || skippedCount > 0
                    ? $"{rejectedCount} rejected, {skippedCount} skipped"
                    : null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upload docs for project {Id}", project.Id);
            throw new ProjectStorageException("Failed to upload documentation", ex);
        }
    }

    public async Task<string> ReadDocContentAsync(int projectId, string fileName, CancellationToken cancellationToken = default)
    {
        var project = await _db.Projects.FindAsync([projectId], cancellationToken)
            ?? throw new ProjectStorageException($"Project with ID {projectId} not found");

        var doc = await _db.ProjectDocs
            .FirstOrDefaultAsync(d => d.ProjectId == projectId && d.FileName == fileName, cancellationToken)
            ?? throw new ProjectStorageException($"Document '{fileName}' not found");

        var projectPath = GetProjectPath(project.Id);
        var filePath = doc.DocType == DocType.Demo
            ? Path.Combine(projectPath, "demo", fileName)
            : Path.Combine(projectPath, "docs", fileName);

        if (!File.Exists(filePath))
        {
            throw new ProjectStorageException($"Document file not found: {fileName}");
        }

        return await File.ReadAllTextAsync(filePath, cancellationToken);
    }

    public async Task DeleteProjectAsync(int projectId, CancellationToken cancellationToken = default)
    {
        var project = await _db.Projects
            .Include(p => p.Documents)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken)
            ?? throw new ProjectStorageException($"Project with ID {projectId} not found");

        _logger.LogDebug("Deleting project: {Id}", project.Id);

        // Delete files
        var projectPath = GetProjectPath(project.Id);
        if (Directory.Exists(projectPath))
        {
            Directory.Delete(projectPath, recursive: true);
        }

        // Delete from database (cascades to documents)
        _db.Projects.Remove(project);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Project deleted: {Id}", project.Id);
    }

    public async Task<Project> SetProjectStatusAsync(int projectId, ProjectStatus status, CancellationToken cancellationToken = default)
    {
        var project = await _db.Projects.FindAsync([projectId], cancellationToken)
            ?? throw new ProjectStorageException($"Project with ID {projectId} not found");

        var oldStatus = project.Status;
        project.Status = status;
        project.UpdatedAt = DateTime.UtcNow;

        if (status == ProjectStatus.Live && oldStatus != ProjectStatus.Live)
        {
            project.PublishedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Project {Id} status changed: {OldStatus} -> {NewStatus}",
            project.Id, oldStatus, status);

        return project;
    }

    public string GetDemoPath(int projectId)
    {
        return Path.Combine(_projectsPath, projectId.ToString(), "demo");
    }

    private string GetProjectPath(int projectId)
    {
        return Path.Combine(_projectsPath, projectId.ToString());
    }

    public async Task<IReadOnlyList<ProjectFile>> GetProjectFilesAsync(int projectId, ProjectFileType? filter = null, CancellationToken cancellationToken = default)
    {
        var query = _db.ProjectFiles.Where(f => f.ProjectId == projectId);

        if (filter.HasValue)
        {
            query = query.Where(f => f.FileType == filter.Value);
        }

        return await query
            .OrderBy(f => f.FileType)
            .ThenBy(f => f.RelativePath)
            .ToListAsync(cancellationToken);
    }

    public async Task DeleteFileAsync(int projectId, int fileId, CancellationToken cancellationToken = default)
    {
        var file = await _db.ProjectFiles
            .FirstOrDefaultAsync(f => f.Id == fileId && f.ProjectId == projectId, cancellationToken)
            ?? throw new ProjectStorageException($"File with ID {fileId} not found in project {projectId}");

        // Only allow deleting individual files for certain types
        if (file.FileType == ProjectFileType.Thumbnail)
        {
            var project = await _db.Projects.FindAsync([projectId], cancellationToken)
                ?? throw new ProjectStorageException($"Project with ID {projectId} not found");

            var projectPath = GetProjectPath(projectId);
            var filePath = Path.Combine(projectPath, file.RelativePath);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            project.ThumbnailPath = null;
            project.UpdatedAt = DateTime.UtcNow;
        }

        _db.ProjectFiles.Remove(file);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("File deleted: {FileName} from project {ProjectId}", file.FileName, projectId);
    }
}
