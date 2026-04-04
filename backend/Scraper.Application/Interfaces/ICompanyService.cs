using Scraper.Application.DTOs;

namespace Scraper.Application.Interfaces;

public interface ICompanyService
{
    Task<IReadOnlyList<CompanyListItemDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<CompanyDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<CompanyLocationListItemDto>> GetLocationsAsync(Guid id, CancellationToken cancellationToken);
    Task<CompanyDetailDto> CreateAsync(CreateCompanyRequest request, CancellationToken cancellationToken);
    Task<CompanyDetailDto?> UpdateAsync(Guid id, UpdateCompanyRequest request, CancellationToken cancellationToken);
    Task<ToggleCompanyResponseDto?> ToggleAsync(Guid id, CancellationToken cancellationToken);
    Task<CompanySyncQueuedDto?> QueueSyncAsync(Guid id, CancellationToken cancellationToken);
}
