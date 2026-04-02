namespace Scraper.Application.DTOs;

public sealed record SourceSummaryDto(
    Guid Id,
    string Name,
    string BaseUrl,
    bool IsActive);
