namespace Scraper.Application.DTOs;

public sealed record PythonExtractedLocationDto(
    string? Name,
    string? Street,
    string? City,
    string? Region,
    string? PostalCode,
    string? Country,
    string? Phone,
    string? Hours,
    double? Latitude,
    double? Longitude,
    string? ExternalId,
    string? RawFragment);
