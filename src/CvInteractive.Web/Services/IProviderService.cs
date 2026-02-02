using CvInteractive.Web.Data.Entities;

namespace CvInteractive.Web.Services;

/// <summary>
/// Service for managing LLM providers and their API keys.
/// </summary>
public interface IProviderService
{
    /// <summary>
    /// Gets all available providers (built-in + custom), excluding the generic "custom" placeholder.
    /// </summary>
    Task<IReadOnlyList<LlmProvider>> GetAllProvidersAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets the API key for a specific provider.
    /// </summary>
    Task<string?> GetApiKeyAsync(string providerId, CancellationToken ct = default);

    /// <summary>
    /// Sets (upserts) the API key for a specific provider.
    /// </summary>
    Task SetApiKeyAsync(string providerId, string apiKey, CancellationToken ct = default);

    /// <summary>
    /// Creates a new custom provider.
    /// </summary>
    Task<CustomProvider> CreateCustomProviderAsync(CustomProvider provider, CancellationToken ct = default);

    /// <summary>
    /// Updates an existing custom provider.
    /// </summary>
    Task UpdateCustomProviderAsync(CustomProvider provider, CancellationToken ct = default);

    /// <summary>
    /// Deletes a custom provider by ID.
    /// </summary>
    Task DeleteCustomProviderAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Gets all custom providers.
    /// </summary>
    Task<IReadOnlyList<CustomProvider>> GetCustomProvidersAsync(CancellationToken ct = default);

    /// <summary>
    /// Fetches available models from an OpenAI-compatible endpoint.
    /// </summary>
    Task<IReadOnlyList<string>> FetchModelsAsync(string endpoint, string? apiKey, CancellationToken ct = default);
}
