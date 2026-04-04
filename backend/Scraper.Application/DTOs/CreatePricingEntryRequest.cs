using System.ComponentModel.DataAnnotations;
using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed class CreatePricingEntryRequest : IValidatableObject
{
    [Required]
    [StringLength(300)]
    public string Service { get; init; } = string.Empty;

    public decimal? Price { get; init; }

    [Required]
    [StringLength(8)]
    public string Currency { get; init; } = string.Empty;

    [Required]
    public PricingBillingModel BillingModel { get; init; } = PricingBillingModel.Project;

    public bool IsStartingPrice { get; init; }

    [StringLength(1000)]
    public string? SourceUrl { get; init; }

    [Required]
    public PricingSourceType SourceType { get; init; } = PricingSourceType.FirstParty;

    [Required]
    public PricingVisibilityType VisibilityType { get; init; } = PricingVisibilityType.PageVisible;

    public bool IsInferred { get; init; }

    [StringLength(2000)]
    public string? Note { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Service))
        {
            yield return new ValidationResult("Service is required.", new[] { nameof(Service) });
        }

        if (string.IsNullOrWhiteSpace(Currency))
        {
            yield return new ValidationResult("Currency is required.", new[] { nameof(Currency) });
        }
        else if (!Currency.All(char.IsLetter))
        {
            yield return new ValidationResult("Currency must contain letters only.", new[] { nameof(Currency) });
        }

        if (Price.HasValue && Price.Value < 0)
        {
            yield return new ValidationResult("Price cannot be negative.", new[] { nameof(Price) });
        }

        if (!string.IsNullOrWhiteSpace(SourceUrl) && !Uri.TryCreate(SourceUrl, UriKind.Absolute, out _))
        {
            yield return new ValidationResult("SourceUrl must be a valid absolute URL.", new[] { nameof(SourceUrl) });
        }
    }
}
