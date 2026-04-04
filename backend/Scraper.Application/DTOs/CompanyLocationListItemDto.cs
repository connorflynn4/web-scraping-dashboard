namespace Scraper.Application.DTOs;

public sealed record CompanyLocationListItemDto(
    Guid Id,
    Guid CompanyId,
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
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
