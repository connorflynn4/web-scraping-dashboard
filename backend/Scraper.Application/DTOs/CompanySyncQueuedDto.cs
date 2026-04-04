using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed record CompanySyncQueuedDto(
    Guid CompanyId,
    Guid JobId,
    JobStatus Status,
    DateTime CreatedAtUtc);
