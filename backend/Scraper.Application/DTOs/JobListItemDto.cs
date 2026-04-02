using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed record JobListItemDto(
    Guid Id,
    Guid SourceId,
    string SourceName,
    JobStatus Status,
    int AttemptCount,
    string TriggeredBy,
    DateTime CreatedAtUtc,
    DateTime? StartedAtUtc,
    DateTime? FinishedAtUtc,
    string? ErrorMessage);
