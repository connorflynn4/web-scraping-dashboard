using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed record PricingCompetitorDto(
    Guid Id,
    Guid PricingAnalysisId,
    string Name,
    string Website,
    string Location,
    string SourceUrl,
    bool PricingVisible,
    PricingVisibilityType VisibilityType,
    PricingResearchModel PricingModel,
    decimal? PriceMin,
    decimal? PriceMax,
    PricingSourceType SourceType,
    PricingConfidenceLevel Confidence,
    PricingInferredDto Inferred,
    string? Notes,
    int SortOrder,
    IReadOnlyList<PricingEntryDto> Entries);
