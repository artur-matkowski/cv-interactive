namespace CvInteractive.Web.Data.Entities;

/// <summary>
/// Records individual LLM API usage for analytics and monitoring.
/// </summary>
public class LlmUsageRecord
{
    public int Id { get; set; }

    /// <summary>
    /// The slug associated with this request (null for admin preview).
    /// </summary>
    public string? Slug { get; set; }

    /// <summary>
    /// The model used for this request.
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// Approximate tokens in the request (input).
    /// </summary>
    public int TokensIn { get; set; }

    /// <summary>
    /// Approximate tokens in the response (output).
    /// </summary>
    public int TokensOut { get; set; }

    /// <summary>
    /// Request duration in milliseconds.
    /// </summary>
    public int DurationMs { get; set; }

    /// <summary>
    /// Whether the request succeeded.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Error message if the request failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// When the request was made.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
