namespace Scraper.Application.DTOs;

public sealed record ResultListItemDto(
    Guid Id,
    Guid JobId,
    Guid SourceId,
    Guid? CompanyId,
    string? CompanyName,
    string? ExternalId,
    string? LocationName,
    string? Street,
    string? City,
    string? Region,
    string? PostalCode,
    string? Country,
    string? Phone,
    string? HoursJson,
    double? Latitude,
    double? Longitude,
    string? RawJson,
    string Hash,
    DateTime CreatedAtUtc);
