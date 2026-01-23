namespace CvInteractive.Core.Entities;

public class DemoDocument
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Filename { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Project Project { get; set; } = null!;
}
