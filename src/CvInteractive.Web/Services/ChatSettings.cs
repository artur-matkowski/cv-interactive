namespace CvInteractive.Web.Services;

/// <summary>
/// Runtime settings for the chat LLM provider.
/// These values are populated from the database configuration.
/// </summary>
public class ChatSettings
{
    public const string SectionName = "Chat";

    /// <summary>
    /// The API endpoint URL.
    /// </summary>
    public string Endpoint { get; set; } = "https://api.groq.com/openai/v1";

    /// <summary>
    /// The API key for authentication.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// The model to use.
    /// </summary>
    public string Model { get; set; } = "llama-3.3-70b-versatile";

    /// <summary>
    /// Request timeout in seconds.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 120;
}
