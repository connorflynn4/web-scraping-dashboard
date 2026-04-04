using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed record CompanyListItemDto(
    Guid Id,
    string Name,
    string Industry,
    string Slug,
    string Website,
    string AdapterKey,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? LastSyncedAtUtc,
    Guid? LastSyncJobId,
    JobStatus? LatestJobStatus,
    int LocationCount);
