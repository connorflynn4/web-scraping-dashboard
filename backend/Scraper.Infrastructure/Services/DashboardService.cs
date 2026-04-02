using Microsoft.EntityFrameworkCore;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;
using Scraper.Domain.Enums;
using Scraper.Infrastructure.Persistence;

namespace Scraper.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _dbContext;

    public DashboardService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var todayUtc = DateTime.UtcNow.Date;
        var tomorrowUtc = todayUtc.AddDays(1);

        var totalSources = await _dbContext.Sources.CountAsync(cancellationToken);
        var activeSources = await _dbContext.Sources.CountAsync(source => source.IsActive, cancellationToken);
        var jobsToday = await _dbContext.ScrapeJobs.CountAsync(
            job => job.CreatedAtUtc >= todayUtc && job.CreatedAtUtc < tomorrowUtc,
            cancellationToken);
        var pendingJobs = await _dbContext.ScrapeJobs.CountAsync(job => job.Status == JobStatus.Pending, cancellationToken);
        var runningJobs = await _dbContext.ScrapeJobs.CountAsync(job => job.Status == JobStatus.Running, cancellationToken);
        var succeededJobs = await _dbContext.ScrapeJobs.CountAsync(job => job.Status == JobStatus.Succeeded, cancellationToken);
        var failedJobs = await _dbContext.ScrapeJobs.CountAsync(job => job.Status == JobStatus.Failed, cancellationToken);
        var totalResults = await _dbContext.ScrapeResults.CountAsync(cancellationToken);

        var recentJobs = await _dbContext.ScrapeJobs
            .AsNoTracking()
            .OrderByDescending(job => job.CreatedAtUtc)
            .Take(5)
            .Select(job => new RecentJobDto(
                job.Id,
                job.SourceId,
                job.Source.Name,
                job.Status,
                job.AttemptCount,
                job.TriggeredBy,
                job.CreatedAtUtc,
                job.StartedAtUtc,
                job.FinishedAtUtc,
                job.ErrorMessage))
            .ToListAsync(cancellationToken);

        return new DashboardSummaryDto(
            totalSources,
            activeSources,
            jobsToday,
            pendingJobs,
            runningJobs,
            succeededJobs,
            failedJobs,
            totalResults,
            recentJobs);
    }
}
