using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed record PricingEntryDto(
    Guid Id,
    Guid PricingCompetitorId,
    string Service,
    decimal? Price,
    string Currency,
    PricingBillingModel BillingModel,
    bool IsStartingPrice,
    string? SourceUrl,
    PricingSourceType SourceType,
    PricingVisibilityType VisibilityType,
    bool IsInferred,
    string? Note);
