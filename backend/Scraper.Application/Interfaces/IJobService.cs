using Scraper.Application.DTOs;

namespace Scraper.Application.Interfaces;

public interface IJobService
{
    Task<IReadOnlyList<JobListItemDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<JobDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<JobDetailDto> CreateAsync(CreateJobRequest request, CancellationToken cancellationToken);
    Task<RetryJobResponseDto?> RetryAsync(Guid id, CancellationToken cancellationToken);
}
