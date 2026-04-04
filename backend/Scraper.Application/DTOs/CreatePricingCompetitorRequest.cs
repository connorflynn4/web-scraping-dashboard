using System.ComponentModel.DataAnnotations;

namespace Scraper.Application.DTOs;

public sealed class CreatePricingCompetitorRequest : IValidatableObject
{
    [Required]
    [StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [StringLength(160)]
    public string Location { get; init; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string SourceUrl { get; init; } = string.Empty;

    [StringLength(2000)]
    public string? Notes { get; init; }

    public int SortOrder { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            yield return new ValidationResult("Name is required.", new[] { nameof(Name) });
        }

        if (string.IsNullOrWhiteSpace(Location))
        {
            yield return new ValidationResult("Location is required.", new[] { nameof(Location) });
        }

        if (string.IsNullOrWhiteSpace(SourceUrl))
        {
            yield return new ValidationResult("SourceUrl is required.", new[] { nameof(SourceUrl) });
        }
        else if (!Uri.TryCreate(SourceUrl, UriKind.Absolute, out _))
        {
            yield return new ValidationResult("SourceUrl must be a valid absolute URL.", new[] { nameof(SourceUrl) });
        }
    }
}
