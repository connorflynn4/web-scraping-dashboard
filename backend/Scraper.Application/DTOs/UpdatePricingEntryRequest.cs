using System.ComponentModel.DataAnnotations;
using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed class UpdatePricingEntryRequest : IValidatableObject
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
        foreach (var validationResult in new CreatePricingEntryRequest
                 {
                     Service = Service,
                     Price = Price,
                     Currency = Currency,
                     BillingModel = BillingModel,
                     IsStartingPrice = IsStartingPrice,
                     SourceUrl = SourceUrl,
                     SourceType = SourceType,
                     VisibilityType = VisibilityType,
                     IsInferred = IsInferred,
                     Note = Note
                 }.Validate(validationContext))
        {
            yield return validationResult;
        }
    }
}
