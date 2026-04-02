namespace Scraper.Application.DTOs;

public sealed record PendingJobDto(
    Guid JobId,
    Guid SourceId,
    DateTime CreatedAtUtc);
