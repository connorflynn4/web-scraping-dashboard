using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed record RecentSyncJobDto(
    Guid Id,
    Guid CompanyId,
    string CompanyName,
    JobStatus Status,
    int AttemptCount,
    string TriggeredBy,
    DateTime CreatedAtUtc,
    DateTime? StartedAtUtc,
    DateTime? FinishedAtUtc,
    string? ErrorMessage);
