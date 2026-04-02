using Microsoft.Extensions.Options;
using Scraper.Application.Interfaces;
using Scraper.Infrastructure.Logging;
using Scraper.Infrastructure.Options;

namespace Scraper.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly IOptionsMonitor<WorkerOptions> _workerOptions;
    private readonly HashSet<Guid> _inFlightJobs = new();
    private readonly object _inFlightLock = new();

    public Worker(
        ILogger<Worker> logger,
        IServiceScopeFactory serviceScopeFactory,
        IOptionsMonitor<WorkerOptions> workerOptions)
    {
        _logger = logger;
        _serviceScopeFactory = serviceScopeFactory;
        _workerOptions = workerOptions;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var staleJobRecoveryService = scope.ServiceProvider.GetRequiredService<IStaleJobRecoveryService>();
                var pollingService = scope.ServiceProvider.GetRequiredService<IJobPollingService>();
                var jobExecutor = scope.ServiceProvider.GetRequiredService<IJobExecutor>();

                await staleJobRecoveryService.RecoverStaleJobsAsync(stoppingToken);
                var pendingJobs = await pollingService.GetPendingJobsAsync(stoppingToken);

                var jobsToProcess = pendingJobs
                    .Where(job => TryMarkInFlight(job.JobId))
                    .ToList();

                if (jobsToProcess.Count > 0)
                {
                    _logger.LogInformationSafe(
                        "Worker picked up {JobCount} pending job(s) at {Timestamp}.",
                        jobsToProcess.Count,
                        DateTimeOffset.UtcNow);
                }

                foreach (var job in jobsToProcess)
                {
                    try
                    {
                        await jobExecutor.ExecuteAsync(job.JobId, stoppingToken);
                    }
                    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception exception)
                    {
                        _logger.LogErrorSafe(
                            exception,
                            "Job {JobId} bubbled an unexpected exception to the worker loop.",
                            job.JobId);
                    }
                    finally
                    {
                        MarkCompleted(job.JobId);
                    }
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogErrorSafe(exception, "The worker polling loop encountered an unexpected error.");
            }

            var delay = TimeSpan.FromSeconds(Math.Max(1, _workerOptions.CurrentValue.PollIntervalSeconds));

            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    // This in-memory guard avoids duplicate processing within a single worker instance.
    private bool TryMarkInFlight(Guid jobId)
    {
        lock (_inFlightLock)
        {
            return _inFlightJobs.Add(jobId);
        }
    }

    private void MarkCompleted(Guid jobId)
    {
        lock (_inFlightLock)
        {
            _inFlightJobs.Remove(jobId);
        }
    }
}
