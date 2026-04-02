using Scraper.Application.DTOs;

namespace Scraper.Application.Interfaces;

public interface IJobPollingService
{
    Task<IReadOnlyList<PendingJobDto>> GetPendingJobsAsync(CancellationToken cancellationToken);
}
