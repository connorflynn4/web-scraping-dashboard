using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed record PricingInferredDto(
    PricingInferredTier? Tier,
    IReadOnlyList<decimal> EstimatedRange);
