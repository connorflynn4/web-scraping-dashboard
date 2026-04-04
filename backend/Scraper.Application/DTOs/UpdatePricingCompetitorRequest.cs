using System.ComponentModel.DataAnnotations;
using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed class UpdatePricingCompetitorRequest : IValidatableObject
{
    [Required]
    [StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [StringLength(160)]
    public string Location { get; init; } = string.Empty;

    [StringLength(1000)]
    public string? Website { get; init; }

    [Required]
    [StringLength(1000)]
    public string SourceUrl { get; init; } = string.Empty;

    public bool PricingVisible { get; init; }

    [Required]
    public PricingVisibilityType VisibilityType { get; init; } = PricingVisibilityType.NotFound;

    [Required]
    public PricingResearchModel PricingModel { get; init; } = PricingResearchModel.CustomQuote;

    public decimal? PriceMin { get; init; }

    public decimal? PriceMax { get; init; }

    [Required]
    public PricingSourceType SourceType { get; init; } = PricingSourceType.InferredOnly;

    [Required]
    public PricingConfidenceLevel Confidence { get; init; } = PricingConfidenceLevel.Low;

    public PricingInferredTier? InferredTier { get; init; }

    public string? InferredEstimatedRangeJson { get; init; }

    [StringLength(4000)]
    public string? Notes { get; init; }

    public int SortOrder { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var validationResult in new CreatePricingCompetitorRequest
                 {
                     Name = Name,
                     Location = Location,
                     Website = Website,
                     SourceUrl = SourceUrl,
                     PricingVisible = PricingVisible,
                     VisibilityType = VisibilityType,
                     PricingModel = PricingModel,
                     PriceMin = PriceMin,
                     PriceMax = PriceMax,
                     SourceType = SourceType,
                     Confidence = Confidence,
                     InferredTier = InferredTier,
                     InferredEstimatedRangeJson = InferredEstimatedRangeJson,
                     Notes = Notes,
                     SortOrder = SortOrder
                 }.Validate(validationContext))
        {
            yield return validationResult;
        }
    }
}
