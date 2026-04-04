using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json;
using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed class CreatePricingCompetitorRequest : IValidatableObject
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

        if (!string.IsNullOrWhiteSpace(Website) && !Uri.TryCreate(Website, UriKind.Absolute, out _))
        {
            yield return new ValidationResult("Website must be a valid absolute URL.", new[] { nameof(Website) });
        }

        if (PriceMin.HasValue && PriceMin.Value < 0)
        {
            yield return new ValidationResult("PriceMin cannot be negative.", new[] { nameof(PriceMin) });
        }

        if (PriceMax.HasValue && PriceMax.Value < 0)
        {
            yield return new ValidationResult("PriceMax cannot be negative.", new[] { nameof(PriceMax) });
        }

        if (PriceMin.HasValue && PriceMax.HasValue && PriceMin > PriceMax)
        {
            yield return new ValidationResult("PriceMin cannot be greater than PriceMax.", new[] { nameof(PriceMin), nameof(PriceMax) });
        }

        if (!string.IsNullOrWhiteSpace(InferredEstimatedRangeJson) && !IsValidJson(InferredEstimatedRangeJson))
        {
            yield return new ValidationResult("InferredEstimatedRangeJson must be valid JSON.", new[] { nameof(InferredEstimatedRangeJson) });
        }
    }

    private static bool IsValidJson(string value)
    {
        var bytes = Encoding.UTF8.GetBytes(value);
        var reader = new Utf8JsonReader(bytes);

        try
        {
            using var _ = JsonDocument.ParseValue(ref reader);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
