using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;
using Scraper.Domain.Entities;
using Scraper.Domain.Enums;
using Scraper.Infrastructure.Logging;
using Scraper.Infrastructure.Persistence;

namespace Scraper.Infrastructure.Services;

public class JobExecutor : IJobExecutor
{
    private const int MaxStoredErrorLength = 1000;

    private readonly AppDbContext _dbContext;
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
    private readonly IPageFetcherFactory _pageFetcherFactory;
    private readonly IExtractionOrchestrator _extractionOrchestrator;
    private readonly IResultPersistenceService _resultPersistenceService;
    private readonly ICompanySyncExecutionService _companySyncExecutionService;
    private readonly ILogger<JobExecutor> _logger;

    public JobExecutor(
        AppDbContext dbContext,
        IDbContextFactory<AppDbContext> dbContextFactory,
        IPageFetcherFactory pageFetcherFactory,
        IExtractionOrchestrator extractionOrchestrator,
        IResultPersistenceService resultPersistenceService,
        ICompanySyncExecutionService companySyncExecutionService,
        ILogger<JobExecutor> logger)
    {
        _dbContext = dbContext;
        _dbContextFactory = dbContextFactory;
        _pageFetcherFactory = pageFetcherFactory;
        _extractionOrchestrator = extractionOrchestrator;
        _resultPersistenceService = resultPersistenceService;
        _companySyncExecutionService = companySyncExecutionService;
        _logger = logger;
    }

    public async Task ExecuteAsync(Guid jobId, CancellationToken cancellationToken)
    {
        var totalStopwatch = Stopwatch.StartNew();

        var job = await _dbContext.ScrapeJobs
            .Include(existing => existing.Source)
            .ThenInclude(source => source.Company)
            .Include(existing => existing.Source)
            .ThenInclude(source => source.ExtractionProfile)
            .SingleOrDefaultAsync(existing => existing.Id == jobId, cancellationToken);

        if (job is null)
        {
            _logger.LogWarningSafe("Job {JobId} was not found when the worker attempted execution.", jobId);
            return;
        }

        if (job.Status != JobStatus.Pending)
        {
            _logger.LogInformationSafe(
                "Skipping job {JobId} because its current status is {JobStatus}.",
                job.Id,
                job.Status);
            return;
        }

        if (job.Source is null)
        {
            await FailJobAsync(job.Id, job.SourceId, "The source for this job could not be loaded.", null);
            return;
        }

        if (!job.Source.IsActive)
        {
            await FailJobAsync(job.Id, job.SourceId, "The source for this job is inactive.", null);
            return;
        }

        if (job.Source.Company is not null)
        {
            await ExecuteCompanySyncAsync(job, totalStopwatch, cancellationToken);
            return;
        }

        if (job.Source.ExtractionProfile is null)
        {
            await FailJobAsync(job.Id, job.SourceId, "The source is missing an extraction profile.", null);
            return;
        }

        try
        {
            job.Status = JobStatus.Running;
            job.AttemptCount += 1;
            job.StartedAtUtc ??= DateTime.UtcNow;
            job.FinishedAtUtc = null;
            job.ErrorMessage = null;

            await _dbContext.SaveChangesAsync(cancellationToken);

            var fetchStopwatch = Stopwatch.StartNew();
            var pageFetcher = _pageFetcherFactory.Create(job.Source.SourceType);
            var html = await pageFetcher.FetchAsync(job.Source.BaseUrl, cancellationToken);
            fetchStopwatch.Stop();

            var extractionStopwatch = Stopwatch.StartNew();
            var records = await _extractionOrchestrator.ExtractAsync(
                job.Source,
                job.Source.ExtractionProfile,
                html,
                cancellationToken);
            extractionStopwatch.Stop();

            var persistenceSummary = await _resultPersistenceService.PersistAsync(job, records, cancellationToken);

            job.Status = JobStatus.Succeeded;
            job.FinishedAtUtc = DateTime.UtcNow;
            job.ErrorMessage = null;

            await _dbContext.SaveChangesAsync(CancellationToken.None);

            totalStopwatch.Stop();

            _logger.LogInformationSafe(
                "Job {JobId} for source {SourceId} ({SourceName}) succeeded. Mode={ExtractionMode}, FetchMs={FetchMs}, Extracted={ExtractedCount}, Inserted={InsertedCount}, Duplicates={DuplicateCount}, TotalMs={TotalMs}.",
                job.Id,
                job.SourceId,
                job.Source.Name,
                job.Source.ExtractionProfile.Mode,
                fetchStopwatch.ElapsedMilliseconds,
                persistenceSummary.TotalExtracted,
                persistenceSummary.Inserted,
                persistenceSummary.SkippedDuplicates,
                totalStopwatch.ElapsedMilliseconds);
        }
        catch (Exception exception)
        {
            await FailJobAsync(job.Id, job.SourceId, exception.Message, exception);
        }
    }

    private async Task ExecuteCompanySyncAsync(
        ScrapeJob job,
        Stopwatch totalStopwatch,
        CancellationToken cancellationToken)
    {
        try
        {
            job.Status = JobStatus.Running;
            job.AttemptCount += 1;
            job.StartedAtUtc ??= DateTime.UtcNow;
            job.FinishedAtUtc = null;
            job.ErrorMessage = null;

            await _dbContext.SaveChangesAsync(cancellationToken);

            var persistenceSummary = await _companySyncExecutionService.ExecuteAsync(
                job,
                job.Source.Company!,
                cancellationToken);

            job.Status = JobStatus.Succeeded;
            job.FinishedAtUtc = DateTime.UtcNow;
            job.ErrorMessage = null;

            await _dbContext.SaveChangesAsync(CancellationToken.None);

            totalStopwatch.Stop();

            _logger.LogInformationSafe(
                "Company sync job {JobId} for company {CompanyId} ({CompanyName}) succeeded. Adapter={AdapterKey}, Inserted={InsertedCount}, Updated={UpdatedCount}, Deactivated={DeactivatedCount}, ActiveLocations={ActiveLocationCount}, TotalMs={TotalMs}.",
                job.Id,
                job.Source.Company!.Id,
                job.Source.Company.Name,
                job.Source.Company.AdapterKey,
                persistenceSummary.Inserted,
                persistenceSummary.Updated,
                persistenceSummary.Deactivated,
                persistenceSummary.ActiveLocationCount,
                totalStopwatch.ElapsedMilliseconds);
        }
        catch (Exception exception)
        {
            await FailJobAsync(job.Id, job.SourceId, exception.Message, exception);
        }
    }

    private async Task FailJobAsync(
        Guid jobId,
        Guid sourceId,
        string message,
        Exception? exception)
    {
        var trimmedMessage = TrimError(message);

        try
        {
            var trackedJob = _dbContext.ChangeTracker.Entries<ScrapeJob>()
                .Select(entry => entry.Entity)
                .SingleOrDefault(existing => existing.Id == jobId);

            if (trackedJob is not null)
            {
                trackedJob.Status = JobStatus.Failed;
                trackedJob.FinishedAtUtc = DateTime.UtcNow;
                trackedJob.ErrorMessage = trimmedMessage;
            }

            await _dbContext.SaveChangesAsync(CancellationToken.None);
        }
        catch (Exception persistenceException)
        {
            await TryPersistFailureStateWithFreshContextAsync(jobId, trimmedMessage);
            _logger.LogErrorSafe(
                persistenceException,
                "Persisting the failure state for job {JobId} required a recovery path.",
                jobId);
        }

        if (exception is null)
        {
            _logger.LogWarningSafe(
                "Job {JobId} for source {SourceId} failed validation: {Message}",
                jobId,
                sourceId,
                trimmedMessage);
            return;
        }

        _logger.LogErrorSafe(
            exception,
            "Job {JobId} for source {SourceId} failed: {Message}",
            jobId,
            sourceId,
            trimmedMessage);
    }

    private async Task TryPersistFailureStateWithFreshContextAsync(Guid jobId, string errorMessage)
    {
        try
        {
            await using var recoveryContext = await _dbContextFactory.CreateDbContextAsync(CancellationToken.None);
            var job = await recoveryContext.ScrapeJobs.SingleOrDefaultAsync(
                existing => existing.Id == jobId,
                CancellationToken.None);

            if (job is null)
            {
                return;
            }

            job.Status = JobStatus.Failed;
            job.FinishedAtUtc = DateTime.UtcNow;
            job.ErrorMessage = errorMessage;

            await recoveryContext.SaveChangesAsync(CancellationToken.None);
        }
        catch (Exception recoveryException)
        {
            _logger.LogErrorSafe(
                recoveryException,
                "Persisting the failure state for job {JobId} failed even after retrying with a fresh DbContext.",
                jobId);
        }
    }

    private static string TrimError(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return "Unknown worker execution error.";
        }

        var trimmed = message.Trim();
        return trimmed.Length <= MaxStoredErrorLength
            ? trimmed
            : trimmed[..MaxStoredErrorLength];
    }
}
