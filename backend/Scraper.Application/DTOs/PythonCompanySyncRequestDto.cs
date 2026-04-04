namespace Scraper.Application.DTOs;

public sealed record PythonCompanySyncRequestDto(
    Guid CompanyId,
    string CompanyName,
    string Slug,
    string Website,
    string AdapterKey,
    string SourceUrl);
