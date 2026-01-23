namespace CvInteractive.Core.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveDemoZipAsync(int projectId, Stream zipStream, string fileName);
    Task<string> SaveThumbnailAsync(int projectId, Stream imageStream, string fileName);
    Task DeleteDemoAsync(int projectId);
    Task DeleteThumbnailAsync(string path);
    string GetDemoBasePath(int projectId);
    bool DemoExists(int projectId);
}
