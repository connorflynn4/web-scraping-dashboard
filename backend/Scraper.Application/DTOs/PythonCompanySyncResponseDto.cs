namespace Scraper.Application.DTOs;

public sealed record PythonCompanySyncResponseDto(
    string SourceUrl,
    string AdapterKey,
    int LocationCount,
    IReadOnlyList<PythonCompanyLocationDto> Locations,
    bool UsedFallback,
    string SyncMode,
    PythonCompanySyncDiagnosticsDto Diagnostics);
