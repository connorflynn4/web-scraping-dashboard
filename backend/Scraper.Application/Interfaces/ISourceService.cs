using Scraper.Application.DTOs;

namespace Scraper.Application.Interfaces;

public interface ISourceService
{
    Task<IReadOnlyList<SourceListItemDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<SourceDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<SourceDetailDto> CreateAsync(CreateSourceRequest request, CancellationToken cancellationToken);
    Task<SourceDetailDto?> UpdateAsync(Guid id, UpdateSourceRequest request, CancellationToken cancellationToken);
    Task<ToggleSourceResponseDto?> ToggleAsync(Guid id, CancellationToken cancellationToken);
}
