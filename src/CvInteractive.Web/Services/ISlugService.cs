using CvInteractive.Web.Models;

namespace CvInteractive.Web.Services;

/// <summary>
/// Service for managing slug access and validation.
/// </summary>
public interface ISlugService
{
    /// <summary>
    /// Validates a slug and increments usage if valid.
    /// </summary>
    /// <returns>The slug if valid and not exhausted, null otherwise.</returns>
    Task<SlugValidationResult> ValidateAndConsumeEntryAsync(string slugValue);

    /// <summary>
    /// Gets a slug without consuming an entry (for checking status).
    /// </summary>
    Task<Slug?> GetSlugAsync(string slugValue);
}

public record SlugValidationResult(
    bool IsValid,
    bool IsExhausted,
    Slug? Slug,
    string? ErrorMessage
);
