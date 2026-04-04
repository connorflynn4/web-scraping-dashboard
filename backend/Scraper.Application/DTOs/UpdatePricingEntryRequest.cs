using System.ComponentModel.DataAnnotations;
using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed class UpdatePricingEntryRequest : IValidatableObject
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
        foreach (var validationResult in new CreatePricingEntryRequest
                 {
                     Service = Service,
                     Price = Price,
                     Currency = Currency,
                     BillingModel = BillingModel,
                     IsStartingPrice = IsStartingPrice,
                     Note = Note
                 }.Validate(validationContext))
        {
            yield return validationResult;
        }
    }
}
