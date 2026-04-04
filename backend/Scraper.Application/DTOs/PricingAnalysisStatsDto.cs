namespace Scraper.Application.DTOs;

public sealed record PricingAnalysisStatsDto(
    int CompetitorCount,
    int EntryCount,
    int ProjectPriceCount,
    decimal? MinProjectPrice,
    decimal? MaxProjectPrice,
    decimal? AverageProjectPrice,
    string? StatsCurrency);
