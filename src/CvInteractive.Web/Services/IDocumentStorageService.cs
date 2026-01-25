namespace CvInteractive.Web.Services;

/// <summary>
/// Service for managing global context documents stored on disk.
/// </summary>
public interface IDocumentStorageService
{
    /// <summary>
    /// Lists all documents in the storage directory.
    /// </summary>
    Task<IReadOnlyList<DocumentInfo>> ListDocumentsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads a new document or overwrites an existing one.
    /// </summary>
    Task<DocumentInfo> UploadDocumentAsync(string fileName, Stream content, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the content of a document.
    /// </summary>
    Task<string> ReadDocumentAsync(string fileName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a document.
    /// </summary>
    Task DeleteDocumentAsync(string fileName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all documents concatenated as a single context string.
    /// </summary>
    Task<string> GetAllDocumentsAsContextAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Information about a stored document.
/// </summary>
public record DocumentInfo(
    string FileName,
    long SizeBytes,
    DateTime ModifiedAt);
