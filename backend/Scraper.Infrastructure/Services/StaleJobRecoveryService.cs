using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Scraper.Application.Interfaces;
using Scraper.Domain.Enums;
using Scraper.Infrastructure.Logging;
using Scraper.Infrastructure.Options;
using Scraper.Infrastructure.Persistence;

namespace Scraper.Infrastructure.Services;

public class StaleJobRecoveryService : IStaleJobRecoveryService
{
    private const string StaleJobErrorMessage = "Marked failed because the job was stuck in Running state.";

    private readonly AppDbContext _dbContext;
    private readonly IOptions<WorkerOptions> _workerOptions;
    private readonly ILogger<StaleJobRecoveryService> _logger;

    public StaleJobRecoveryService(
        AppDbContext dbContext,
        IOptions<WorkerOptions> workerOptions,
        ILogger<StaleJobRecoveryService> logger)
    {
        _dbContext = dbContext;
        _workerOptions = workerOptions;
        _logger = logger;
    }

    public async Task<int> RecoverStaleJobsAsync(CancellationToken cancellationToken)
    {
        var thresholdMinutes = Math.Max(1, _workerOptions.Value.StaleJobThresholdMinutes);
        var staleThresholdUtc = DateTime.UtcNow.AddMinutes(-thresholdMinutes);

        var staleJobs = await _dbContext.ScrapeJobs
            .Where(job =>
                job.Status == JobStatus.Running &&
                job.StartedAtUtc != null &&
                job.StartedAtUtc < staleThresholdUtc)
            .ToListAsync(cancellationToken);

        if (staleJobs.Count == 0)
        {
            return 0;
        }

        var nowUtc = DateTime.UtcNow;

        foreach (var staleJob in staleJobs)
        {
            staleJob.Status = JobStatus.Failed;
            staleJob.FinishedAtUtc = nowUtc;
            staleJob.ErrorMessage = StaleJobErrorMessage;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogWarningSafe(
            "Recovered {RecoveredJobCount} stale running job(s) older than {ThresholdMinutes} minute(s).",
            staleJobs.Count,
            thresholdMinutes);

        return staleJobs.Count;
    }
}
