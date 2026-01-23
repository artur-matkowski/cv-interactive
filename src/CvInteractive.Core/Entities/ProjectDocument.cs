namespace CvInteractive.Core.Entities;

public class ProjectDocument
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Filename { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string DocType { get; set; } = "general";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Project Project { get; set; } = null!;
}
