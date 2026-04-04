namespace Scraper.Application.DTOs;

public sealed record CompanyLocationPersistenceSummaryDto(
    int Inserted,
    int Updated,
    int Deactivated,
    int ActiveLocationCount);
