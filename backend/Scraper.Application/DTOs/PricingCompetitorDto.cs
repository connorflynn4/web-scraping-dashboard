namespace Scraper.Application.DTOs;

public sealed record PricingCompetitorDto(
    Guid Id,
    Guid PricingAnalysisId,
    string Name,
    string Location,
    string SourceUrl,
    string? Notes,
    int SortOrder,
    IReadOnlyList<PricingEntryDto> Entries);
