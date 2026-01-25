using CvInteractive.Web.Data.Entities;

namespace CvInteractive.Web.Services;

/// <summary>
/// Service for tracking and querying LLM usage statistics.
/// </summary>
public interface ILlmUsageService
{
    /// <summary>
    /// Records an LLM usage event.
    /// </summary>
    Task RecordUsageAsync(LlmUsageRecord record, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets usage summary for the specified time period.
    /// </summary>
    Task<UsageSummary> GetSummaryAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets usage breakdown by slug for the specified time period.
    /// </summary>
    Task<IReadOnlyList<SlugUsageSummary>> GetUsageBySlugAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets daily usage totals for the specified time period.
    /// </summary>
    Task<IReadOnlyList<DailyUsage>> GetDailyUsageAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the most recent usage records.
    /// </summary>
    Task<IReadOnlyList<LlmUsageRecord>> GetRecentRecordsAsync(int count = 50, CancellationToken cancellationToken = default);
}

/// <summary>
/// Overall usage summary for a time period.
/// </summary>
public record UsageSummary(
    int TotalRequests,
    int SuccessfulRequests,
    int FailedRequests,
    long TotalTokensIn,
    long TotalTokensOut,
    double AverageDurationMs);

/// <summary>
/// Usage summary for a specific slug.
/// </summary>
public record SlugUsageSummary(
    string? Slug,
    int RequestCount,
    long TokensIn,
    long TokensOut);

/// <summary>
/// Usage totals for a specific day.
/// </summary>
public record DailyUsage(
    DateOnly Date,
    int RequestCount,
    long TokensIn,
    long TokensOut);
