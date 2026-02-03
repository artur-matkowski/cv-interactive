namespace CvInteractive.Web.Data.Entities;

/// <summary>
/// Stores API keys per provider, allowing different keys for different providers.
/// </summary>
public class ProviderApiKey
{
    public int Id { get; set; }

    /// <summary>
    /// The provider identifier (e.g., "groq", "cerebras", "custom:my-server").
    /// </summary>
    public string ProviderId { get; set; } = string.Empty;

    /// <summary>
    /// The API key for this provider.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// When this API key was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// JSON array of model identifiers fetched from the provider's /models endpoint.
    /// When null, falls back to hardcoded defaults from LlmProviderCatalog.
    /// </summary>
    public string? ModelsJson { get; set; }

    /// <summary>
    /// When the models list was last fetched from the provider.
    /// </summary>
    public DateTime? ModelsFetchedAt { get; set; }
}
