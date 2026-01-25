namespace CvInteractive.Web.Services;

/// <summary>
/// Settings for document storage.
/// </summary>
public class DocumentStorageSettings
{
    public const string SectionName = "DocumentStorage";

    /// <summary>
    /// Base path for storing documents. Defaults to ./data/documents.
    /// </summary>
    public string BasePath { get; set; } = "./data/documents";

    /// <summary>
    /// Maximum file size in bytes (default 1MB).
    /// </summary>
    public long MaxFileSizeBytes { get; set; } = 1024 * 1024;

    /// <summary>
    /// Allowed file extensions.
    /// </summary>
    public string[] AllowedExtensions { get; set; } = [".md", ".txt"];
}

/// <summary>
/// File-based document storage service.
/// </summary>
public class DocumentStorageService : IDocumentStorageService
{
    private readonly DocumentStorageSettings _settings;
    private readonly ILogger<DocumentStorageService> _logger;
    private readonly string _documentsPath;

    public DocumentStorageService(
        Microsoft.Extensions.Options.IOptions<DocumentStorageSettings> settings,
        ILogger<DocumentStorageService> logger)
    {
        _settings = settings.Value;
        _logger = logger;

        // Resolve to absolute path
        _documentsPath = Path.GetFullPath(_settings.BasePath);

        // Ensure directory exists
        if (!Directory.Exists(_documentsPath))
        {
            Directory.CreateDirectory(_documentsPath);
            _logger.LogInformation("Created documents directory: {Path}", _documentsPath);
        }
    }

    public Task<IReadOnlyList<DocumentInfo>> ListDocumentsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogTrace("Listing documents in {Path}", _documentsPath);

        var documents = new List<DocumentInfo>();

        if (!Directory.Exists(_documentsPath))
        {
            _logger.LogTrace("Documents directory does not exist");
            return Task.FromResult<IReadOnlyList<DocumentInfo>>(documents);
        }

        foreach (var extension in _settings.AllowedExtensions)
        {
            foreach (var file in Directory.GetFiles(_documentsPath, $"*{extension}"))
            {
                var info = new FileInfo(file);
                documents.Add(new DocumentInfo(
                    info.Name,
                    info.Length,
                    info.LastWriteTimeUtc));
            }
        }

        _logger.LogTrace("Found {Count} documents", documents.Count);

        return Task.FromResult<IReadOnlyList<DocumentInfo>>(
            documents.OrderBy(d => d.FileName).ToList());
    }

    public async Task<DocumentInfo> UploadDocumentAsync(string fileName, Stream content, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Uploading document: {FileName}", fileName);

        // Validate file name
        var sanitizedName = SanitizeFileName(fileName);
        var extension = Path.GetExtension(sanitizedName).ToLowerInvariant();

        if (!_settings.AllowedExtensions.Contains(extension))
        {
            _logger.LogWarning("Rejected upload of {FileName}: invalid extension {Extension}",
                fileName, extension);
            throw new DocumentStorageException($"File extension '{extension}' is not allowed. Allowed: {string.Join(", ", _settings.AllowedExtensions)}");
        }

        // Check file size
        if (content.CanSeek && content.Length > _settings.MaxFileSizeBytes)
        {
            _logger.LogWarning("Rejected upload of {FileName}: file too large ({Size} bytes)",
                fileName, content.Length);
            throw new DocumentStorageException($"File exceeds maximum size of {_settings.MaxFileSizeBytes / 1024}KB");
        }

        var filePath = Path.Combine(_documentsPath, sanitizedName);

        // Ensure we're still in the documents directory (prevent path traversal)
        var fullPath = Path.GetFullPath(filePath);
        if (!fullPath.StartsWith(_documentsPath))
        {
            _logger.LogWarning("Path traversal attempt detected: {FileName}", fileName);
            throw new DocumentStorageException("Invalid file name");
        }

        await using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);

        var buffer = new byte[8192];
        long totalBytes = 0;
        int bytesRead;

        while ((bytesRead = await content.ReadAsync(buffer, cancellationToken)) > 0)
        {
            totalBytes += bytesRead;
            if (totalBytes > _settings.MaxFileSizeBytes)
            {
                // Clean up partial file
                fileStream.Close();
                File.Delete(filePath);

                _logger.LogWarning("Upload aborted for {FileName}: exceeded max size during streaming",
                    fileName);
                throw new DocumentStorageException($"File exceeds maximum size of {_settings.MaxFileSizeBytes / 1024}KB");
            }

            await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
        }

        var info = new FileInfo(filePath);
        var result = new DocumentInfo(info.Name, info.Length, info.LastWriteTimeUtc);

        _logger.LogInformation("Document uploaded: {FileName} ({Size} bytes)", result.FileName, result.SizeBytes);

        return result;
    }

    public async Task<string> ReadDocumentAsync(string fileName, CancellationToken cancellationToken = default)
    {
        _logger.LogTrace("Reading document: {FileName}", fileName);

        var sanitizedName = SanitizeFileName(fileName);
        var filePath = Path.Combine(_documentsPath, sanitizedName);

        var fullPath = Path.GetFullPath(filePath);
        if (!fullPath.StartsWith(_documentsPath))
        {
            _logger.LogWarning("Path traversal attempt detected: {FileName}", fileName);
            throw new DocumentStorageException("Invalid file name");
        }

        if (!File.Exists(filePath))
        {
            _logger.LogWarning("Document not found: {FileName}", fileName);
            throw new DocumentStorageException($"Document '{fileName}' not found");
        }

        var content = await File.ReadAllTextAsync(filePath, cancellationToken);

        _logger.LogTrace("Document read: {FileName} ({Length} chars)", fileName, content.Length);

        return content;
    }

    public Task DeleteDocumentAsync(string fileName, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Deleting document: {FileName}", fileName);

        var sanitizedName = SanitizeFileName(fileName);
        var filePath = Path.Combine(_documentsPath, sanitizedName);

        var fullPath = Path.GetFullPath(filePath);
        if (!fullPath.StartsWith(_documentsPath))
        {
            _logger.LogWarning("Path traversal attempt detected: {FileName}", fileName);
            throw new DocumentStorageException("Invalid file name");
        }

        if (!File.Exists(filePath))
        {
            _logger.LogWarning("Document not found for deletion: {FileName}", fileName);
            throw new DocumentStorageException($"Document '{fileName}' not found");
        }

        File.Delete(filePath);

        _logger.LogInformation("Document deleted: {FileName}", fileName);

        return Task.CompletedTask;
    }

    public async Task<string> GetAllDocumentsAsContextAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogTrace("Building context from all documents");

        var documents = await ListDocumentsAsync(cancellationToken);

        if (documents.Count == 0)
        {
            _logger.LogTrace("No documents found for context");
            return string.Empty;
        }

        var contextBuilder = new System.Text.StringBuilder();

        foreach (var doc in documents)
        {
            var content = await ReadDocumentAsync(doc.FileName, cancellationToken);

            contextBuilder.AppendLine($"### {doc.FileName}");
            contextBuilder.AppendLine();
            contextBuilder.AppendLine(content);
            contextBuilder.AppendLine();
        }

        var context = contextBuilder.ToString();

        _logger.LogTrace("Built context from {DocCount} documents ({Length} chars)",
            documents.Count, context.Length);

        return context;
    }

    private static string SanitizeFileName(string fileName)
    {
        // Remove directory separators and invalid characters
        var name = Path.GetFileName(fileName);
        var invalidChars = Path.GetInvalidFileNameChars();

        foreach (var c in invalidChars)
        {
            name = name.Replace(c, '_');
        }

        return name;
    }
}

/// <summary>
/// Exception thrown when document storage operations fail.
/// </summary>
public class DocumentStorageException : Exception
{
    public DocumentStorageException(string message) : base(message) { }
}
