using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;
using Scraper.Domain.Enums;
using Scraper.Infrastructure.Options;
using Scraper.Infrastructure.Persistence;

namespace Scraper.Infrastructure.Services;

public class JobPollingService : IJobPollingService
{
    private readonly AppDbContext _dbContext;
    private readonly IOptions<WorkerOptions> _workerOptions;

    public JobPollingService(AppDbContext dbContext, IOptions<WorkerOptions> workerOptions)
    {
        _dbContext = dbContext;
        _workerOptions = workerOptions;
    }

    public async Task<IReadOnlyList<PendingJobDto>> GetPendingJobsAsync(CancellationToken cancellationToken)
    {
        var batchSize = Math.Max(1, _workerOptions.Value.BatchSize);

        return await _dbContext.ScrapeJobs
            .AsNoTracking()
            .Where(job => job.Status == JobStatus.Pending)
            .OrderBy(job => job.CreatedAtUtc)
            .ThenBy(job => job.Id)
            .Take(batchSize)
            .Select(job => new PendingJobDto(job.Id, job.SourceId, job.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }
}
