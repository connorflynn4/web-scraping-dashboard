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

        var companySyncJobs = _dbContext.ScrapeJobs
            .Where(job => job.Source.IsSystemManaged);

        var totalCompanies = await _dbContext.Companies.CountAsync(cancellationToken);
        var activeCompanies = await _dbContext.Companies.CountAsync(company => company.IsActive, cancellationToken);
        var totalLocations = await _dbContext.CompanyLocations.CountAsync(location => location.IsActive, cancellationToken);
        var jobsToday = await companySyncJobs.CountAsync(
            job => job.CreatedAtUtc >= todayUtc && job.CreatedAtUtc < tomorrowUtc,
            cancellationToken);
        var pendingJobs = await companySyncJobs.CountAsync(job => job.Status == JobStatus.Pending, cancellationToken);
        var runningJobs = await companySyncJobs.CountAsync(job => job.Status == JobStatus.Running, cancellationToken);
        var succeededJobs = await companySyncJobs.CountAsync(job => job.Status == JobStatus.Succeeded, cancellationToken);
        var failedJobs = await companySyncJobs.CountAsync(job => job.Status == JobStatus.Failed, cancellationToken);

        var recentJobs = await companySyncJobs
            .AsNoTracking()
            .OrderByDescending(job => job.CreatedAtUtc)
            .Take(5)
            .Select(job => new RecentSyncJobDto(
                job.Id,
                job.Source.Company!.Id,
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
            totalCompanies,
            activeCompanies,
            totalLocations,
            jobsToday,
            pendingJobs,
            runningJobs,
            succeededJobs,
            failedJobs,
            recentJobs);
    }
}
