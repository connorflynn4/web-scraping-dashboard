using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed record SourceDetailDto(
    Guid Id,
    string Name,
    string BaseUrl,
    SourceType SourceType,
    bool IsActive,
    DateTime CreatedAtUtc,
    int TotalJobs,
    int TotalResults,
    ExtractionProfileDto? ExtractionProfile);
