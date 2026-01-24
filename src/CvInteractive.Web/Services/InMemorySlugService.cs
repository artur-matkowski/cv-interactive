using System.Collections.Concurrent;
using CvInteractive.Web.Models;

namespace CvInteractive.Web.Services;

/// <summary>
/// In-memory implementation of slug service for walking skeleton.
/// </summary>
public class InMemorySlugService : ISlugService
{
    private readonly ConcurrentDictionary<string, Slug> _slugs = new();
    private readonly ILogger<InMemorySlugService> _logger;

    public InMemorySlugService(ILogger<InMemorySlugService> logger)
    {
        _logger = logger;
        SeedDemoSlug();
    }

    private void SeedDemoSlug()
    {
        var demoSlug = new Slug
        {
            Value = "test-slug",
            EntryLimit = 10,
            EntriesUsed = 0,
            IsActive = true
        };
        _slugs.TryAdd(demoSlug.Value, demoSlug);
        _logger.LogInformation("Seeded demo slug: {SlugValue}", demoSlug.Value);
    }

    public Task<SlugValidationResult> ValidateAndConsumeEntryAsync(string slugValue)
    {
        _logger.LogDebug("Validating slug: {SlugValue}", slugValue);

        if (!_slugs.TryGetValue(slugValue, out var slug))
        {
            _logger.LogDebug("Slug not found: {SlugValue}", slugValue);
            return Task.FromResult(new SlugValidationResult(
                IsValid: false,
                IsExhausted: false,
                Slug: null,
                ErrorMessage: "Slug not found"
            ));
        }

        if (!slug.IsActive)
        {
            _logger.LogDebug("Slug inactive: {SlugValue}", slugValue);
            return Task.FromResult(new SlugValidationResult(
                IsValid: false,
                IsExhausted: false,
                Slug: slug,
                ErrorMessage: "Slug is inactive"
            ));
        }

        if (slug.IsExhausted)
        {
            _logger.LogInformation("Slug exhausted: {SlugValue}", slugValue);
            return Task.FromResult(new SlugValidationResult(
                IsValid: false,
                IsExhausted: true,
                Slug: slug,
                ErrorMessage: "Entry limit reached"
            ));
        }

        slug.EntriesUsed++;
        _logger.LogInformation(
            "Slug validated: {SlugValue}, entries remaining: {EntriesRemaining}",
            slugValue,
            slug.EntriesRemaining
        );

        return Task.FromResult(new SlugValidationResult(
            IsValid: true,
            IsExhausted: false,
            Slug: slug,
            ErrorMessage: null
        ));
    }
}
