using CvInteractive.Web.Data;
using CvInteractive.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Web.Services;

/// <summary>
/// Service for managing LLM configuration settings persisted in the database.
/// </summary>
public class LlmConfigService : ILlmConfigService
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<LlmConfigService> _logger;

    public LlmConfigService(
        AppDbContext dbContext,
        ILogger<LlmConfigService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<LlmConfiguration> GetConfigurationAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogTrace("Retrieving LLM configuration from database");

        var config = await _dbContext.LlmConfigurations
            .FirstOrDefaultAsync(cancellationToken);

        if (config == null)
        {
            _logger.LogWarning("No LLM configuration found in database, returning defaults");
            return new LlmConfiguration();
        }

        _logger.LogTrace("LLM configuration retrieved. Model: {Model}, Endpoint: {Endpoint}",
            config.Model, config.Endpoint);

        return config;
    }

    public async Task UpdateConfigurationAsync(LlmConfiguration config, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Updating LLM configuration. Model: {Model}, Endpoint: {Endpoint}",
            config.Model, config.Endpoint);

        var existing = await _dbContext.LlmConfigurations
            .FirstOrDefaultAsync(cancellationToken);

        if (existing == null)
        {
            _logger.LogDebug("No existing configuration, creating new entry");
            config.Id = 1;
            config.UpdatedAt = DateTime.UtcNow;
            _dbContext.LlmConfigurations.Add(config);
        }
        else
        {
            existing.Provider = config.Provider;
            existing.ApiKey = config.ApiKey;
            existing.Endpoint = config.Endpoint;
            existing.Model = config.Model;
            existing.SystemPrompt = config.SystemPrompt;
            existing.DefaultTemperature = config.DefaultTemperature;
            existing.DefaultMaxTokens = config.DefaultMaxTokens;
            existing.TimeoutSeconds = config.TimeoutSeconds;
            existing.UpdatedAt = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("LLM configuration updated successfully. Model: {Model}", config.Model);
    }

    public async Task<ChatSettings> GetEffectiveChatSettingsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogTrace("Building effective chat settings");

        var dbConfig = await GetConfigurationAsync(cancellationToken);

        var settings = new ChatSettings
        {
            Endpoint = dbConfig.Endpoint,
            Model = dbConfig.Model,
            TimeoutSeconds = dbConfig.TimeoutSeconds,
            ApiKey = dbConfig.ApiKey
        };

        if (string.IsNullOrEmpty(settings.ApiKey))
        {
            var provider = LlmProviderCatalog.GetProvider(dbConfig.Provider);
            if (provider?.RequiresApiKey == true)
            {
                _logger.LogWarning("No API key configured for provider {Provider}. LLM requests will fail.", dbConfig.Provider);
            }
        }

        _logger.LogTrace("Effective chat settings built. Provider: {Provider}, Endpoint: {Endpoint}, Model: {Model}",
            dbConfig.Provider, settings.Endpoint, settings.Model);

        return settings;
    }
}
