namespace Scraper.Application.DTOs;

public sealed record PricingExportCompetitorDto(
    string Name,
    string Location,
    IReadOnlyList<PricingExportEntryDto> Pricing,
    string Source);
