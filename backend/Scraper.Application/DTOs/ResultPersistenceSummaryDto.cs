namespace Scraper.Application.DTOs;

public sealed record ResultPersistenceSummaryDto(
    int TotalExtracted,
    int Inserted,
    int SkippedDuplicates);
