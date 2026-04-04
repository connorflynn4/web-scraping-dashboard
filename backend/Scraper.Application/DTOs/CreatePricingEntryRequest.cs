using System.ComponentModel.DataAnnotations;
using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed class CreatePricingEntryRequest : IValidatableObject
{
    [Required]
    [StringLength(300)]
    public string Service { get; init; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999.99")]
    public decimal Price { get; init; }

    [Required]
    [StringLength(8)]
    public string Currency { get; init; } = string.Empty;

    [Required]
    public PricingBillingModel BillingModel { get; init; } = PricingBillingModel.Project;

    public bool IsStartingPrice { get; init; }

    [StringLength(500)]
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
    }
}
