using System.IO.Compression;
using CvInteractive.Core.Interfaces;

namespace CvInteractive.Infrastructure.FileStorage;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _basePath;

    public LocalFileStorageService(string basePath)
    {
        _basePath = basePath;
        Directory.CreateDirectory(Path.Combine(_basePath, "demos"));
        Directory.CreateDirectory(Path.Combine(_basePath, "thumbnails"));
    }

    public async Task<string> SaveDemoZipAsync(int projectId, Stream zipStream, string fileName)
    {
        var demoPath = GetDemoBasePath(projectId);

        if (Directory.Exists(demoPath))
        {
            Directory.Delete(demoPath, true);
        }
        Directory.CreateDirectory(demoPath);

        var tempZipPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.zip");
        try
        {
            await using (var fileStream = File.Create(tempZipPath))
            {
                await zipStream.CopyToAsync(fileStream);
            }

            ZipFile.ExtractToDirectory(tempZipPath, demoPath);

            var indexPath = FindIndexHtml(demoPath);
            if (indexPath == null)
            {
                throw new InvalidOperationException("ZIP archive must contain an index.html file");
            }

            return Path.GetRelativePath(demoPath, indexPath);
        }
        finally
        {
            if (File.Exists(tempZipPath))
            {
                File.Delete(tempZipPath);
            }
        }
    }

    public async Task<string> SaveThumbnailAsync(int projectId, Stream imageStream, string fileName)
    {
        var extension = Path.GetExtension(fileName);
        var thumbnailPath = Path.Combine(_basePath, "thumbnails", $"{projectId}{extension}");

        if (File.Exists(thumbnailPath))
        {
            File.Delete(thumbnailPath);
        }

        await using var fileStream = File.Create(thumbnailPath);
        await imageStream.CopyToAsync(fileStream);

        return $"/thumbnails/{projectId}{extension}";
    }

    public Task DeleteDemoAsync(int projectId)
    {
        var demoPath = GetDemoBasePath(projectId);
        if (Directory.Exists(demoPath))
        {
            Directory.Delete(demoPath, true);
        }
        return Task.CompletedTask;
    }

    public Task DeleteThumbnailAsync(string path)
    {
        var fullPath = Path.Combine(_basePath, path.TrimStart('/'));
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
        return Task.CompletedTask;
    }

    public string GetDemoBasePath(int projectId)
    {
        return Path.Combine(_basePath, "demos", projectId.ToString());
    }

    public bool DemoExists(int projectId)
    {
        var demoPath = GetDemoBasePath(projectId);
        return Directory.Exists(demoPath) && FindIndexHtml(demoPath) != null;
    }

    private static string? FindIndexHtml(string directory)
    {
        var indexPath = Path.Combine(directory, "index.html");
        if (File.Exists(indexPath))
        {
            return indexPath;
        }

        foreach (var subDir in Directory.GetDirectories(directory))
        {
            var subIndexPath = Path.Combine(subDir, "index.html");
            if (File.Exists(subIndexPath))
            {
                return subIndexPath;
            }
        }

        return null;
    }
}
