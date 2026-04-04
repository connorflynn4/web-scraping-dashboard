namespace Scraper.Application.DTOs;

public sealed record PythonCompanySyncDiagnosticsDto(
    string ProviderUsed,
    bool UsedBrowser,
    int CandidateCount,
    IReadOnlyList<string> WarningMessages);
