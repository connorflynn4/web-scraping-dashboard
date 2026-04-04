namespace Scraper.Application.DTOs;

public sealed record PythonCompanyLocationDto(
    string? ExternalId,
    string? LocationName,
    string? Street,
    string? City,
    string? Region,
    string? PostalCode,
    string? Country,
    string? Phone,
    string? Hours,
    double? Latitude,
    double? Longitude,
    string? RawFragment);
