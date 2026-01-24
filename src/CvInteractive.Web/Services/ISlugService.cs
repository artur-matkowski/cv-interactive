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
    Task<SlugValidationResult> ValidateAndConsumeEntryAsync(string slugValue);
}

public record SlugValidationResult(
    bool IsValid,
    bool IsExhausted,
    Slug? Slug,
    string? ErrorMessage
);
