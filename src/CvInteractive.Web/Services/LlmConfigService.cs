using CvInteractive.Web.Data;
using CvInteractive.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CvInteractive.Web.Services;

/// <summary>
/// Service for managing LLM configuration settings persisted in the database.
/// </summary>
public class LlmConfigService : ILlmConfigService
{
    private readonly AppDbContext _dbContext;
    private readonly ChatSettings _envSettings;
    private readonly ILogger<LlmConfigService> _logger;

    public LlmConfigService(
        AppDbContext dbContext,
        IOptions<ChatSettings> envSettings,
        ILogger<LlmConfigService> logger)
    {
        _dbContext = dbContext;
        _envSettings = envSettings.Value;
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

        // Database config provides endpoint, model, and timeout
        // API key always comes from environment/config (never stored in DB)
        var settings = new ChatSettings
        {
            Endpoint = dbConfig.Endpoint,
            Model = dbConfig.Model,
            TimeoutSeconds = dbConfig.TimeoutSeconds,
            ApiKey = _envSettings.ApiKey
        };

        if (string.IsNullOrEmpty(settings.ApiKey))
        {
            _logger.LogWarning("No API key configured. LLM requests will fail.");
        }

        _logger.LogTrace("Effective chat settings built. Endpoint: {Endpoint}, Model: {Model}",
            settings.Endpoint, settings.Model);

        return settings;
    }
}
