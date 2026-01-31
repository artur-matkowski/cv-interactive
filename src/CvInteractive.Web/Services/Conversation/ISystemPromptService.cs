namespace CvInteractive.Web.Services.Conversation;

/// <summary>
/// Service for managing configurable system prompts stored in the database.
/// </summary>
public interface ISystemPromptService
{
    /// <summary>
    /// Gets a prompt by key. Returns the database value if available, otherwise the default.
    /// </summary>
    Task<string> GetPromptAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all prompts with their current values (from DB or defaults).
    /// </summary>
    Task<IReadOnlyDictionary<string, SystemPromptInfo>> GetAllPromptsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves a prompt to the database.
    /// </summary>
    Task SavePromptAsync(string key, string content, CancellationToken cancellationToken = default);

    /// <summary>
    /// Resets a prompt to its default value by removing the database entry.
    /// </summary>
    Task ResetToDefaultAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the default (hardcoded) value for a prompt key.
    /// </summary>
    string GetDefaultPrompt(string key);
}

/// <summary>
/// Information about a system prompt.
/// </summary>
public record SystemPromptInfo(
    string Key,
    string Content,
    bool IsDefault,
    DateTime? UpdatedAt);

/// <summary>
/// Well-known prompt keys.
/// </summary>
public static class PromptKeys
{
    public const string IndexPhase = "IndexPhase";
    public const string ProjectPhase = "ProjectPhase";
    public const string DemoControl = "DemoControl";
    public const string SummaryGeneration = "SummaryGeneration";

    public static readonly string[] All = [IndexPhase, ProjectPhase, DemoControl, SummaryGeneration];
}
