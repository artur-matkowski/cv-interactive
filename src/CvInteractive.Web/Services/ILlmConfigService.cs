using CvInteractive.Web.Data.Entities;

namespace CvInteractive.Web.Services;

/// <summary>
/// Service for managing LLM configuration settings.
/// </summary>
public interface ILlmConfigService
{
    /// <summary>
    /// Gets the current LLM configuration.
    /// </summary>
    Task<LlmConfiguration> GetConfigurationAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the LLM configuration.
    /// </summary>
    Task UpdateConfigurationAsync(LlmConfiguration config, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the effective ChatSettings based on current configuration.
    /// This merges database config with environment overrides (e.g., API key from env).
    /// </summary>
    Task<ChatSettings> GetEffectiveChatSettingsAsync(CancellationToken cancellationToken = default);
}
