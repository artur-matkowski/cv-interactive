using CvInteractive.Web.Data;
using CvInteractive.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Web.Services;

/// <summary>
/// Service for tracking and querying LLM usage statistics.
/// </summary>
public class LlmUsageService : ILlmUsageService
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<LlmUsageService> _logger;

    public LlmUsageService(AppDbContext dbContext, ILogger<LlmUsageService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task RecordUsageAsync(LlmUsageRecord record, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug(
            "Recording LLM usage. Slug: {Slug}, Model: {Model}, TokensIn: {TokensIn}, TokensOut: {TokensOut}, Success: {Success}",
            record.Slug ?? "(admin)",
            record.Model,
            record.TokensIn,
            record.TokensOut,
            record.Success);

        _dbContext.LlmUsageRecords.Add(record);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogTrace("LLM usage recorded with Id: {Id}", record.Id);
    }

    public async Task<UsageSummary> GetSummaryAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        _logger.LogTrace("Getting usage summary from {From} to {To}", from, to);

        var records = await _dbContext.LlmUsageRecords
            .Where(r => r.CreatedAt >= from && r.CreatedAt < to)
            .ToListAsync(cancellationToken);

        if (records.Count == 0)
        {
            _logger.LogTrace("No usage records found for period");
            return new UsageSummary(0, 0, 0, 0, 0, 0);
        }

        var summary = new UsageSummary(
            TotalRequests: records.Count,
            SuccessfulRequests: records.Count(r => r.Success),
            FailedRequests: records.Count(r => !r.Success),
            TotalTokensIn: records.Sum(r => (long)r.TokensIn),
            TotalTokensOut: records.Sum(r => (long)r.TokensOut),
            AverageDurationMs: records.Average(r => r.DurationMs));

        _logger.LogTrace(
            "Usage summary: {TotalRequests} requests, {TokensIn} tokens in, {TokensOut} tokens out",
            summary.TotalRequests, summary.TotalTokensIn, summary.TotalTokensOut);

        return summary;
    }

    public async Task<IReadOnlyList<SlugUsageSummary>> GetUsageBySlugAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        _logger.LogTrace("Getting usage by slug from {From} to {To}", from, to);

        var records = await _dbContext.LlmUsageRecords
            .Where(r => r.CreatedAt >= from && r.CreatedAt < to)
            .ToListAsync(cancellationToken);

        var result = records
            .GroupBy(r => r.Slug)
            .Select(g => new SlugUsageSummary(
                g.Key,
                g.Count(),
                g.Sum(r => (long)r.TokensIn),
                g.Sum(r => (long)r.TokensOut)))
            .OrderByDescending(s => s.RequestCount)
            .ToList();

        _logger.LogTrace("Found usage for {SlugCount} slugs", result.Count);

        return result;
    }

    public async Task<IReadOnlyList<DailyUsage>> GetDailyUsageAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        _logger.LogTrace("Getting daily usage from {From} to {To}", from, to);

        var records = await _dbContext.LlmUsageRecords
            .Where(r => r.CreatedAt >= from && r.CreatedAt < to)
            .ToListAsync(cancellationToken);

        var dailyUsage = records
            .GroupBy(r => DateOnly.FromDateTime(r.CreatedAt))
            .Select(g => new DailyUsage(
                g.Key,
                g.Count(),
                g.Sum(r => (long)r.TokensIn),
                g.Sum(r => (long)r.TokensOut)))
            .OrderBy(d => d.Date)
            .ToList();

        _logger.LogTrace("Found usage for {DayCount} days", dailyUsage.Count);

        return dailyUsage;
    }

    public async Task<IReadOnlyList<LlmUsageRecord>> GetRecentRecordsAsync(int count = 50, CancellationToken cancellationToken = default)
    {
        _logger.LogTrace("Getting {Count} most recent usage records", count);

        var records = await _dbContext.LlmUsageRecords
            .OrderByDescending(r => r.CreatedAt)
            .Take(count)
            .ToListAsync(cancellationToken);

        _logger.LogTrace("Retrieved {ActualCount} recent records", records.Count);

        return records;
    }
}
