using CvInteractive.Web.Data;
using CvInteractive.Web.Data.Entities;
using CvInteractive.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Web.Services;

/// <summary>
/// Database-backed visitor slug service.
/// </summary>
public class VisitorSlugService : IVisitorSlugService
{
    private readonly AppDbContext _db;
    private readonly ILogger<VisitorSlugService> _logger;

    public VisitorSlugService(AppDbContext db, ILogger<VisitorSlugService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<SlugValidationResult> ValidateAndConsumeEntryAsync(string slugValue)
    {
        _logger.LogDebug("Validating slug: {SlugValue}", slugValue);

        var visitorSlug = await _db.VisitorSlugs
            .Include(s => s.Project)
            .FirstOrDefaultAsync(s => s.Value == slugValue);

        if (visitorSlug == null)
        {
            _logger.LogDebug("Slug not found: {SlugValue}", slugValue);
            return new SlugValidationResult(
                IsValid: false,
                IsExhausted: false,
                Slug: null,
                ErrorMessage: "Slug not found");
        }

        if (!visitorSlug.IsActive)
        {
            _logger.LogDebug("Slug inactive: {SlugValue}", slugValue);
            return new SlugValidationResult(
                IsValid: false,
                IsExhausted: false,
                Slug: ToSlugModel(visitorSlug),
                ErrorMessage: "Slug is inactive");
        }

        if (visitorSlug.IsExpired)
        {
            _logger.LogDebug("Slug expired: {SlugValue}", slugValue);
            return new SlugValidationResult(
                IsValid: false,
                IsExhausted: false,
                Slug: ToSlugModel(visitorSlug),
                ErrorMessage: "Slug has expired");
        }

        if (visitorSlug.IsExhausted)
        {
            _logger.LogInformation("Slug exhausted: {SlugValue}", slugValue);
            return new SlugValidationResult(
                IsValid: false,
                IsExhausted: true,
                Slug: ToSlugModel(visitorSlug),
                ErrorMessage: "Entry limit reached");
        }

        // Check if project is live (if slug is associated with a project)
        if (visitorSlug.Project != null && visitorSlug.Project.Status != ProjectStatus.Live)
        {
            _logger.LogDebug("Project not live for slug: {SlugValue}", slugValue);
            return new SlugValidationResult(
                IsValid: false,
                IsExhausted: false,
                Slug: ToSlugModel(visitorSlug),
                ErrorMessage: "Project is not available");
        }

        // Consume entry
        visitorSlug.EntriesUsed++;
        await _db.SaveChangesAsync();

        _logger.LogInformation(
            "Slug validated: {SlugValue}, entries remaining: {EntriesRemaining}",
            slugValue,
            visitorSlug.EntriesRemaining);

        return new SlugValidationResult(
            IsValid: true,
            IsExhausted: false,
            Slug: ToSlugModel(visitorSlug),
            ErrorMessage: null);
    }

    public async Task<VisitorSlug> CreateSlugAsync(CreateVisitorSlugRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Creating slug: {Value}", request.Value);

        var sanitizedValue = SanitizeSlugValue(request.Value);

        if (await _db.VisitorSlugs.AnyAsync(s => s.Value == sanitizedValue, cancellationToken))
        {
            throw new InvalidOperationException($"Slug '{sanitizedValue}' already exists");
        }

        // Verify project exists if specified
        if (request.ProjectId.HasValue)
        {
            var projectExists = await _db.Projects.AnyAsync(p => p.Id == request.ProjectId.Value, cancellationToken);
            if (!projectExists)
            {
                throw new InvalidOperationException($"Project with ID {request.ProjectId.Value} not found");
            }
        }

        var slug = new VisitorSlug
        {
            Value = sanitizedValue,
            EntryLimit = request.EntryLimit,
            ProjectId = request.ProjectId,
            Label = request.Label,
            ExpiresAt = request.ExpiresAt,
            IsActive = true,
            EntriesUsed = 0,
            CreatedAt = DateTime.UtcNow
        };

        _db.VisitorSlugs.Add(slug);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Slug created: {Value} (ID: {Id})", slug.Value, slug.Id);

        return slug;
    }

    public async Task<VisitorSlug?> GetSlugAsync(string value, CancellationToken cancellationToken = default)
    {
        return await _db.VisitorSlugs
            .Include(s => s.Project)
            .FirstOrDefaultAsync(s => s.Value == value, cancellationToken);
    }

    public async Task<VisitorSlug?> GetSlugByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.VisitorSlugs
            .Include(s => s.Project)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<VisitorSlug>> ListSlugsAsync(int? projectId = null, CancellationToken cancellationToken = default)
    {
        var query = _db.VisitorSlugs
            .Include(s => s.Project)
            .AsQueryable();

        if (projectId.HasValue)
        {
            query = query.Where(s => s.ProjectId == projectId.Value);
        }

        return await query
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<VisitorSlug> UpdateSlugAsync(int id, UpdateVisitorSlugRequest request, CancellationToken cancellationToken = default)
    {
        var slug = await _db.VisitorSlugs.FindAsync([id], cancellationToken)
            ?? throw new InvalidOperationException($"Slug with ID {id} not found");

        if (request.EntryLimit.HasValue) slug.EntryLimit = request.EntryLimit.Value;
        if (request.IsActive.HasValue) slug.IsActive = request.IsActive.Value;
        if (request.Label != null) slug.Label = request.Label;
        if (request.ExpiresAt.HasValue) slug.ExpiresAt = request.ExpiresAt.Value;

        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Slug updated: {Value} (ID: {Id})", slug.Value, slug.Id);

        return slug;
    }

    public async Task DeleteSlugAsync(int id, CancellationToken cancellationToken = default)
    {
        var slug = await _db.VisitorSlugs.FindAsync([id], cancellationToken)
            ?? throw new InvalidOperationException($"Slug with ID {id} not found");

        _db.VisitorSlugs.Remove(slug);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Slug deleted: {Value} (ID: {Id})", slug.Value, slug.Id);
    }

    public async Task<VisitorSlug> ResetUsageAsync(int id, CancellationToken cancellationToken = default)
    {
        var slug = await _db.VisitorSlugs.FindAsync([id], cancellationToken)
            ?? throw new InvalidOperationException($"Slug with ID {id} not found");

        slug.EntriesUsed = 0;
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Slug usage reset: {Value} (ID: {Id})", slug.Value, slug.Id);

        return slug;
    }

    private static Slug ToSlugModel(VisitorSlug visitorSlug)
    {
        return new Slug
        {
            Value = visitorSlug.Value,
            EntryLimit = visitorSlug.EntryLimit,
            EntriesUsed = visitorSlug.EntriesUsed,
            IsActive = visitorSlug.IsActive
        };
    }

    private static string SanitizeSlugValue(string value)
    {
        var sanitized = value.ToLowerInvariant()
            .Replace(' ', '-');

        sanitized = new string(sanitized
            .Where(c => char.IsLetterOrDigit(c) || c == '-')
            .ToArray());

        while (sanitized.Contains("--"))
        {
            sanitized = sanitized.Replace("--", "-");
        }

        return sanitized.Trim('-');
    }
}
