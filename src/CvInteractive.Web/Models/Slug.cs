namespace CvInteractive.Web.Models;

/// <summary>
/// Represents a tracking slug for portfolio access.
/// </summary>
public class Slug
{
    public required string Value { get; init; }
    public required int EntryLimit { get; init; }
    public int EntriesUsed { get; set; }
    public bool IsActive { get; set; } = true;

    public int EntriesRemaining => Math.Max(0, EntryLimit - EntriesUsed);
    public bool IsExhausted => EntriesRemaining <= 0;
}
