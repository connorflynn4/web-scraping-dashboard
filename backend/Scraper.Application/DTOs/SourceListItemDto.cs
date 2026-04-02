using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed record SourceListItemDto(
    Guid Id,
    string Name,
    string BaseUrl,
    SourceType SourceType,
    bool IsActive,
    DateTime CreatedAtUtc,
    ExtractionMode? ExtractionMode,
    JobStatus? LatestJobStatus);
