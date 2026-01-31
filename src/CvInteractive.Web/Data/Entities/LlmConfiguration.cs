namespace CvInteractive.Web.Data.Entities;

/// <summary>
/// Persisted LLM configuration settings.
/// Only one row should exist (singleton pattern via Id=1).
/// </summary>
public class LlmConfiguration
{
    public int Id { get; set; }

    /// <summary>
    /// The provider identifier (e.g., "groq", "cerebras", "custom").
    /// </summary>
    public string Provider { get; set; } = "groq";

    /// <summary>
    /// The API key for the LLM provider.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// The API endpoint URL for the LLM provider.
    /// </summary>
    public string Endpoint { get; set; } = "https://api.groq.com/openai/v1";

    /// <summary>
    /// The model identifier to use.
    /// </summary>
    public string Model { get; set; } = "llama-3.3-70b-versatile";

    /// <summary>
    /// System prompt that defines the LLM's behavior.
    /// </summary>
    public string SystemPrompt { get; set; } = "You are a helpful assistant. Be concise and friendly.";

    /// <summary>
    /// Default temperature for response randomness (0.0 to 2.0).
    /// </summary>
    public double DefaultTemperature { get; set; } = 0.7;

    /// <summary>
    /// Default maximum tokens for responses.
    /// </summary>
    public int DefaultMaxTokens { get; set; } = 2048;

    /// <summary>
    /// Request timeout in seconds.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 120;

    /// <summary>
    /// When the configuration was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
