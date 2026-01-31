namespace CvInteractive.Web.Data.Entities;

/// <summary>
/// Stores configurable system prompts for different conversation phases.
/// </summary>
public class SystemPrompt
{
    public int Id { get; set; }

    /// <summary>
    /// Unique key identifying the prompt type.
    /// Values: "IndexPhase", "ProjectPhase", "DemoControl", "SummaryGeneration"
    /// </summary>
    public string PromptKey { get; set; } = string.Empty;

    /// <summary>
    /// The prompt content. May contain placeholders like {ProjectName}, {DemoControlInstructions}.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// When the prompt was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
