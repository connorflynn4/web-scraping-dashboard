using Microsoft.EntityFrameworkCore;
using Scraper.Application.DTOs;
using Scraper.Application.Exceptions;
using Scraper.Application.Interfaces;
using Scraper.Application.Validation;
using Scraper.Domain.Entities;
using Scraper.Domain.Enums;
using Scraper.Infrastructure.Persistence;

namespace Scraper.Infrastructure.Services;

public class JobService : IJobService
{
    private readonly AppDbContext _dbContext;

    public JobService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<JobListItemDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.ScrapeJobs
            .AsNoTracking()
            .OrderByDescending(job => job.CreatedAtUtc)
            .Select(job => new JobListItemDto(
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
    }

    public async Task<JobDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbContext.ScrapeJobs
            .AsNoTracking()
            .Where(job => job.Id == id)
            .Select(job => new JobDetailDto(
                job.Id,
                job.SourceId,
                new SourceSummaryDto(
                    job.Source.Id,
                    job.Source.Name,
                    job.Source.BaseUrl,
                    job.Source.IsActive),
                job.Status,
                job.AttemptCount,
                job.TriggeredBy,
                job.CreatedAtUtc,
                job.StartedAtUtc,
                job.FinishedAtUtc,
                job.ErrorMessage,
                job.ScrapeResults.Count()))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<JobDetailDto> CreateAsync(CreateJobRequest request, CancellationToken cancellationToken)
    {
        RequestValidator.ValidateAndThrow(request);

        var source = await _dbContext.Sources
            .AsNoTracking()
            .Where(existing => existing.Id == request.SourceId)
            .Select(existing => new { existing.Id, existing.IsActive })
            .SingleOrDefaultAsync(cancellationToken);

        if (source is null)
        {
            throw new DomainRuleException("A scrape job can only be created for an existing source.");
        }

        if (!source.IsActive)
        {
            throw new DomainRuleException("A scrape job cannot be created for an inactive source.");
        }

        var job = new ScrapeJob
        {
            Id = Guid.NewGuid(),
            SourceId = source.Id,
            CreatedAtUtc = DateTime.UtcNow,
            Status = JobStatus.Pending,
            AttemptCount = 0,
            TriggeredBy = "admin",
            StartedAtUtc = null,
            FinishedAtUtc = null,
            ErrorMessage = null
        };

        _dbContext.ScrapeJobs.Add(job);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdRequiredAsync(job.Id, cancellationToken);
    }

    public async Task<RetryJobResponseDto?> RetryAsync(Guid id, CancellationToken cancellationToken)
    {
        var existingJob = await _dbContext.ScrapeJobs
            .AsNoTracking()
            .Where(job => job.Id == id)
            .Select(job => new
            {
                job.Id,
                job.SourceId,
                job.AttemptCount,
                SourceIsActive = job.Source.IsActive
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (existingJob is null)
        {
            return null;
        }

        if (!existingJob.SourceIsActive)
        {
            throw new DomainRuleException("A scrape job cannot be retried while its source is inactive.");
        }

        var retryJob = new ScrapeJob
        {
            Id = Guid.NewGuid(),
            SourceId = existingJob.SourceId,
            CreatedAtUtc = DateTime.UtcNow,
            Status = JobStatus.Pending,
            AttemptCount = existingJob.AttemptCount,
            TriggeredBy = "admin",
            StartedAtUtc = null,
            FinishedAtUtc = null,
            ErrorMessage = null
        };

        _dbContext.ScrapeJobs.Add(retryJob);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new RetryJobResponseDto(
            existingJob.Id,
            retryJob.Id,
            retryJob.SourceId,
            retryJob.Status,
            retryJob.AttemptCount,
            retryJob.TriggeredBy,
            retryJob.CreatedAtUtc);
    }

    private async Task<JobDetailDto> GetByIdRequiredAsync(Guid id, CancellationToken cancellationToken)
    {
        return await GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException($"Job '{id}' was not found after persistence.");
    }
}
