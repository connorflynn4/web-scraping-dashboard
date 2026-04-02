using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed record RetryJobResponseDto(
    Guid OriginalJobId,
    Guid RetryJobId,
    Guid SourceId,
    JobStatus Status,
    int AttemptCount,
    string TriggeredBy,
    DateTime CreatedAtUtc);
