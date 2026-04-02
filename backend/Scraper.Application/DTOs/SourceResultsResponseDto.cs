namespace Scraper.Application.DTOs;

public sealed record SourceResultsResponseDto(
    Guid SourceId,
    string SourceName,
    int TotalCount,
    IReadOnlyList<ResultListItemDto> Results);
