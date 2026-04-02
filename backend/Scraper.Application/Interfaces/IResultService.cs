using Scraper.Application.DTOs;

namespace Scraper.Application.Interfaces;

public interface IResultService
{
    Task<IReadOnlyList<ResultListItemDto>> GetAllAsync(Guid? sourceId, CancellationToken cancellationToken);
    Task<SourceResultsResponseDto?> GetBySourceIdAsync(Guid sourceId, CancellationToken cancellationToken);
}
