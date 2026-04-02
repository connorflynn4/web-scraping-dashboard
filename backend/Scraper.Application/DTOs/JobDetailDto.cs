using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed record JobDetailDto(
    Guid Id,
    Guid SourceId,
    SourceSummaryDto Source,
    JobStatus Status,
    int AttemptCount,
    string TriggeredBy,
    DateTime CreatedAtUtc,
    DateTime? StartedAtUtc,
    DateTime? FinishedAtUtc,
    string? ErrorMessage,
    int ResultCount);
