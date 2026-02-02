namespace CvInteractive.Web.Data.Entities;

/// <summary>
/// User-defined LLM provider configuration stored in the database.
/// Allows adding custom OpenAI-compatible endpoints beyond the built-in providers.
/// </summary>
public class CustomProvider
{
    public int Id { get; set; }

    /// <summary>
    /// Unique identifier slug (e.g., "openai", "local-ollama-2").
    /// Used as the provider ID in LlmConfiguration.Provider.
    /// </summary>
    public string Identifier { get; set; } = string.Empty;

    /// <summary>
    /// Human-readable display name (e.g., "OpenAI", "Local Ollama #2").
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// The API endpoint URL for this provider.
    /// </summary>
    public string Endpoint { get; set; } = string.Empty;

    /// <summary>
    /// Whether this provider requires an API key for authentication.
    /// </summary>
    public bool RequiresApiKey { get; set; } = true;

    /// <summary>
    /// JSON array of available model identifiers (e.g., ["gpt-4", "gpt-3.5-turbo"]).
    /// </summary>
    public string? ModelsJson { get; set; }

    /// <summary>
    /// Display order in the provider dropdown.
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// When this provider was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When this provider was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
