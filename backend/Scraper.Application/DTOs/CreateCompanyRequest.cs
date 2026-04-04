using System.ComponentModel.DataAnnotations;

namespace Scraper.Application.DTOs;

public sealed class CreateCompanyRequest : IValidatableObject
{
    [Required]
    [StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Industry { get; init; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Slug { get; init; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Website { get; init; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string AdapterKey { get; init; } = string.Empty;

    public bool IsActive { get; init; } = true;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            yield return new ValidationResult("Name is required.", new[] { nameof(Name) });
        }

        if (string.IsNullOrWhiteSpace(Industry))
        {
            yield return new ValidationResult("Industry is required.", new[] { nameof(Industry) });
        }

        if (string.IsNullOrWhiteSpace(Slug))
        {
            yield return new ValidationResult("Slug is required.", new[] { nameof(Slug) });
        }
        else if (!IsSlug(Slug))
        {
            yield return new ValidationResult(
                "Slug must use lowercase letters, numbers, and hyphens only.",
                new[] { nameof(Slug) });
        }

        if (string.IsNullOrWhiteSpace(Website))
        {
            yield return new ValidationResult("Website is required.", new[] { nameof(Website) });
        }
        else if (!Uri.TryCreate(Website, UriKind.Absolute, out _))
        {
            yield return new ValidationResult("Website must be a valid absolute URL.", new[] { nameof(Website) });
        }

        if (string.IsNullOrWhiteSpace(AdapterKey))
        {
            yield return new ValidationResult("AdapterKey is required.", new[] { nameof(AdapterKey) });
        }
        else if (!IsAdapterKey(AdapterKey))
        {
            yield return new ValidationResult(
                "AdapterKey must use lowercase letters, numbers, underscores, and hyphens only.",
                new[] { nameof(AdapterKey) });
        }
    }

    private static bool IsSlug(string value) =>
        value.All(character => char.IsLower(character) || char.IsDigit(character) || character == '-');

    private static bool IsAdapterKey(string value) =>
        value.All(character =>
            char.IsLower(character) || char.IsDigit(character) || character is '-' or '_');
}
