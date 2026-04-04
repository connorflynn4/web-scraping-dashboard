using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed record PricingExportCompetitorDto(
    string Name,
    string Website,
    string Location,
    bool PricingVisible,
    PricingVisibilityType VisibilityType,
    PricingResearchModel PricingModel,
    decimal? PriceMin,
    decimal? PriceMax,
    PricingSourceType SourceType,
    PricingConfidenceLevel Confidence,
    PricingInferredDto Inferred,
    IReadOnlyList<PricingExportEntryDto> Pricing,
    string Source);
