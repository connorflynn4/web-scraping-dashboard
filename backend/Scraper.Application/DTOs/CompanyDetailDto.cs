using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed record CompanyDetailDto(
    Guid Id,
    Guid SourceId,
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
