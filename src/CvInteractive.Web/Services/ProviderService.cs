using System.Net.Http.Headers;
using System.Text.Json;
using CvInteractive.Web.Data;
using CvInteractive.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Web.Services;

/// <summary>
/// Service for managing LLM providers and their API keys.
/// </summary>
public class ProviderService : IProviderService
{
    private readonly AppDbContext _dbContext;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ProviderService> _logger;

    public ProviderService(
        AppDbContext dbContext,
        IHttpClientFactory httpClientFactory,
        ILogger<ProviderService> logger)
    {
        _dbContext = dbContext;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<IReadOnlyList<LlmProvider>> GetAllProvidersAsync(CancellationToken ct = default)
    {
        _logger.LogDebug("Getting all providers (built-in + custom)");

        // Get stored models for built-in providers
        var storedApiKeys = await _dbContext.ProviderApiKeys
            .Where(k => k.ModelsJson != null)
            .ToDictionaryAsync(k => k.ProviderId, k => k.ModelsJson, ct);

        _logger.LogDebug("Found {Count} providers with stored models: {Providers}",
            storedApiKeys.Count, string.Join(", ", storedApiKeys.Keys));

        // Get built-in providers, excluding the generic "custom" placeholder
        // Use stored models when available, fallback to hardcoded defaults
        var builtInProviders = LlmProviderCatalog.Providers
            .Where(p => p.Id != "custom")
            .Select(p =>
            {
                if (storedApiKeys.TryGetValue(p.Id, out var modelsJson) && !string.IsNullOrEmpty(modelsJson))
                {
                    var storedModels = ParseModelsJson(modelsJson);
                    if (storedModels.Count > 0)
                    {
                        _logger.LogDebug("Using {Count} stored models for provider {Id}", storedModels.Count, p.Id);
                        return p with { Models = storedModels };
                    }
                }
                _logger.LogDebug("Using {Count} catalog models for provider {Id}", p.Models.Count, p.Id);
                return p;
            })
            .ToList();

        // Get custom providers from database
        var customProviders = await _dbContext.CustomProviders
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.DisplayName)
            .ToListAsync(ct);

        // Convert custom providers to LlmProvider records
        var customLlmProviders = customProviders.Select(cp =>
        {
            var models = ParseModelsJson(cp.ModelsJson);
            return new LlmProvider(
                cp.Identifier,
                cp.DisplayName,
                cp.Endpoint,
                cp.RequiresApiKey,
                models);
        });

        // Merge: built-in first, then custom
        var allProviders = builtInProviders.Concat(customLlmProviders).ToList();

        _logger.LogTrace("Returning {Count} providers ({BuiltIn} built-in, {Custom} custom)",
            allProviders.Count, builtInProviders.Count, customProviders.Count);

        return allProviders;
    }

    public async Task<string?> GetApiKeyAsync(string providerId, CancellationToken ct = default)
    {
        _logger.LogTrace("Getting API key for provider: {ProviderId}", providerId);

        var apiKeyEntry = await _dbContext.ProviderApiKeys
            .FirstOrDefaultAsync(k => k.ProviderId == providerId, ct);

        return apiKeyEntry?.ApiKey;
    }

    public async Task SetApiKeyAsync(string providerId, string apiKey, CancellationToken ct = default)
    {
        _logger.LogDebug("Setting API key for provider: {ProviderId}", providerId);

        var existing = await _dbContext.ProviderApiKeys
            .FirstOrDefaultAsync(k => k.ProviderId == providerId, ct);

        if (existing != null)
        {
            existing.ApiKey = apiKey;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            _dbContext.ProviderApiKeys.Add(new ProviderApiKey
            {
                ProviderId = providerId,
                ApiKey = apiKey,
                UpdatedAt = DateTime.UtcNow
            });
        }

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("API key saved for provider: {ProviderId}", providerId);
    }

    public async Task<CustomProvider> CreateCustomProviderAsync(CustomProvider provider, CancellationToken ct = default)
    {
        _logger.LogDebug("Creating custom provider: {Identifier} ({DisplayName})",
            provider.Identifier, provider.DisplayName);

        provider.CreatedAt = DateTime.UtcNow;
        provider.UpdatedAt = DateTime.UtcNow;

        _dbContext.CustomProviders.Add(provider);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Custom provider created: {Identifier} (ID: {Id})",
            provider.Identifier, provider.Id);

        return provider;
    }

    public async Task UpdateCustomProviderAsync(CustomProvider provider, CancellationToken ct = default)
    {
        _logger.LogDebug("Updating custom provider: {Id} ({Identifier})", provider.Id, provider.Identifier);

        var existing = await _dbContext.CustomProviders.FindAsync(new object[] { provider.Id }, ct)
            ?? throw new InvalidOperationException($"Custom provider with ID {provider.Id} not found");

        existing.Identifier = provider.Identifier;
        existing.DisplayName = provider.DisplayName;
        existing.Endpoint = provider.Endpoint;
        existing.RequiresApiKey = provider.RequiresApiKey;
        existing.ModelsJson = provider.ModelsJson;
        existing.SortOrder = provider.SortOrder;
        existing.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Custom provider updated: {Identifier} (ID: {Id})",
            existing.Identifier, existing.Id);
    }

    public async Task DeleteCustomProviderAsync(int id, CancellationToken ct = default)
    {
        _logger.LogDebug("Deleting custom provider: {Id}", id);

        var provider = await _dbContext.CustomProviders.FindAsync(new object[] { id }, ct);
        if (provider == null)
        {
            _logger.LogWarning("Custom provider not found for deletion: {Id}", id);
            return;
        }

        // Also delete the associated API key if it exists
        var apiKey = await _dbContext.ProviderApiKeys
            .FirstOrDefaultAsync(k => k.ProviderId == provider.Identifier, ct);
        if (apiKey != null)
        {
            _dbContext.ProviderApiKeys.Remove(apiKey);
        }

        _dbContext.CustomProviders.Remove(provider);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Custom provider deleted: {Identifier} (ID: {Id})",
            provider.Identifier, id);
    }

    public async Task<IReadOnlyList<CustomProvider>> GetCustomProvidersAsync(CancellationToken ct = default)
    {
        return await _dbContext.CustomProviders
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.DisplayName)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<string>> FetchModelsAsync(string endpoint, string? apiKey, CancellationToken ct = default)
    {
        _logger.LogDebug("Fetching models from endpoint: {Endpoint}", endpoint);

        try
        {
            var client = _httpClientFactory.CreateClient("LlmApi");
            client.Timeout = TimeSpan.FromSeconds(10);

            var modelsUrl = endpoint.TrimEnd('/') + "/models";

            var request = new HttpRequestMessage(HttpMethod.Get, modelsUrl);
            if (!string.IsNullOrEmpty(apiKey))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            }

            var response = await client.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(ct);
            var modelsResponse = JsonSerializer.Deserialize<OpenAiModelsResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var modelIds = modelsResponse?.Data?
                .Select(m => m.Id)
                .Where(id => !string.IsNullOrEmpty(id))
                .OrderBy(id => id)
                .Select(id => id!) // Assert non-null after Where filter
                .ToList() ?? new List<string>();

            _logger.LogInformation("Fetched {Count} models from {Endpoint}", modelIds.Count, endpoint);

            return modelIds;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch models from {Endpoint}", endpoint);
            throw;
        }
    }

    public async Task<RefreshModelsResult> RefreshModelsAsync(string providerId, CancellationToken ct = default)
    {
        _logger.LogDebug("Refreshing models for provider: {ProviderId}", providerId);

        // Get the built-in provider info
        var provider = LlmProviderCatalog.GetProvider(providerId);
        if (provider == null)
        {
            return new RefreshModelsResult(false, Array.Empty<string>(), $"Provider '{providerId}' not found in catalog", null);
        }

        try
        {
            // Get API key if the provider requires one
            string? apiKey = null;
            if (provider.RequiresApiKey)
            {
                apiKey = await GetApiKeyAsync(providerId, ct);
            }

            // Fetch models from the endpoint
            var models = await FetchModelsAsync(provider.Endpoint, apiKey, ct);

            if (models.Count == 0)
            {
                return new RefreshModelsResult(false, Array.Empty<string>(), "No models returned from endpoint", null);
            }

            // Store the fetched models
            var fetchedAt = DateTime.UtcNow;
            var modelsJson = JsonSerializer.Serialize(models);

            var existing = await _dbContext.ProviderApiKeys
                .FirstOrDefaultAsync(k => k.ProviderId == providerId, ct);

            if (existing != null)
            {
                existing.ModelsJson = modelsJson;
                existing.ModelsFetchedAt = fetchedAt;
            }
            else
            {
                _dbContext.ProviderApiKeys.Add(new ProviderApiKey
                {
                    ProviderId = providerId,
                    ApiKey = string.Empty,
                    ModelsJson = modelsJson,
                    ModelsFetchedAt = fetchedAt,
                    UpdatedAt = fetchedAt
                });
            }

            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Stored {Count} models for provider {ProviderId}", models.Count, providerId);

            return new RefreshModelsResult(true, models, null, fetchedAt);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "HTTP error refreshing models for {ProviderId}", providerId);
            return new RefreshModelsResult(false, Array.Empty<string>(), $"Failed to connect: {ex.Message}", null);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error refreshing models for {ProviderId}", providerId);
            return new RefreshModelsResult(false, Array.Empty<string>(), $"Error: {ex.Message}", null);
        }
    }

    public async Task<StoredModelsInfo?> GetStoredModelsAsync(string providerId, CancellationToken ct = default)
    {
        var apiKey = await _dbContext.ProviderApiKeys
            .FirstOrDefaultAsync(k => k.ProviderId == providerId, ct);

        if (apiKey?.ModelsJson == null || apiKey.ModelsFetchedAt == null)
        {
            return null;
        }

        var models = ParseModelsJson(apiKey.ModelsJson);
        if (models.Count == 0)
        {
            return null;
        }

        return new StoredModelsInfo(models, apiKey.ModelsFetchedAt.Value);
    }

    public async Task ClearStoredModelsAsync(string providerId, CancellationToken ct = default)
    {
        _logger.LogDebug("Clearing stored models for provider: {ProviderId}", providerId);

        var apiKey = await _dbContext.ProviderApiKeys
            .FirstOrDefaultAsync(k => k.ProviderId == providerId, ct);

        if (apiKey != null)
        {
            apiKey.ModelsJson = null;
            apiKey.ModelsFetchedAt = null;
            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Cleared stored models for provider: {ProviderId}", providerId);
        }
    }

    private static IReadOnlyList<string> ParseModelsJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return Array.Empty<string>();

        try
        {
            var models = JsonSerializer.Deserialize<List<string>>(json);
            return models?.Where(m => m != null).ToList() ?? new List<string>();
        }
        catch
        {
            return Array.Empty<string>();
        }
    }

    // OpenAI-compatible models response structure
    private class OpenAiModelsResponse
    {
        public List<OpenAiModel>? Data { get; set; }
    }

    private class OpenAiModel
    {
        public string? Id { get; set; }
    }
}
