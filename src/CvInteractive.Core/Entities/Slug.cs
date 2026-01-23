namespace CvInteractive.Core.Entities;

public class Slug
{
    public int Id { get; set; }
    public string SlugValue { get; set; } = string.Empty;
    public int EntryLimit { get; set; } = 100;
    public int CurrentEntries { get; set; } = 0;
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastAccessedAt { get; set; }

    public bool IsExpired => CurrentEntries >= EntryLimit || !Active;
}
