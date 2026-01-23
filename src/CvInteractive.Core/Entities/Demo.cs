namespace CvInteractive.Core.Entities;

public class Demo
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string EntryHtmlPath { get; set; } = "index.html";
    public string AssetsBundlePath { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Project Project { get; set; } = null!;
}
