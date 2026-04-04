namespace Scraper.Application.DTOs;

public sealed record PricingAnalysisListItemDto(
    Guid Id,
    string Name,
    string Slug,
    string Industry,
    string Location,
    DateTime UpdatedAtUtc,
    int CompetitorCount,
    int EntryCount);
