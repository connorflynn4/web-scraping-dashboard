namespace Scraper.Application.DTOs;

public sealed record PythonExtractionResponseDto(
    string SourceUrl,
    int LocationCount,
    IReadOnlyList<PythonExtractedLocationDto> Locations,
    bool UsedFallback,
    string ExtractionMode,
    PythonExtractionDiagnosticsDto Diagnostics);
