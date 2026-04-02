namespace Scraper.Application.DTOs;

public sealed record ExtractedLocationRecord(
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
    string? RawJson);
