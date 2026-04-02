namespace Scraper.Application.DTOs;

public sealed record PythonExtractionDiagnosticsDto(
    int CleanedTextLength,
    int HtmlLength,
    int ChunkCount,
    string ProviderUsed,
    IReadOnlyList<string> WarningMessages);
