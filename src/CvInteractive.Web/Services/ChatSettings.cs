namespace CvInteractive.Web.Services;

/// <summary>
/// Settings for the chat LLM provider, bound from configuration.
/// </summary>
public class ChatSettings
{
    public const string SectionName = "Chat";

    /// <summary>
    /// The API endpoint URL. Default is Groq (free tier available).
    /// For OpenAI: https://api.openai.com/v1
    /// </summary>
    public string Endpoint { get; set; } = "https://api.groq.com/openai/v1";

    /// <summary>
    /// The API key for authentication. Should be set via environment variable or secrets.
    /// Get free key at: https://console.groq.com
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// The model to use. Default is Llama 3.3 70B on Groq.
    /// Groq models: llama-3.3-70b-versatile, llama-3.1-8b-instant, mixtral-8x7b-32768
    /// OpenAI models: gpt-4o, gpt-4o-mini
    /// </summary>
    public string Model { get; set; } = "llama-3.3-70b-versatile";

    /// <summary>
    /// Request timeout in seconds.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 120;
}
