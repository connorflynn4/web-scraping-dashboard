namespace Scraper.Application.Interfaces;

public interface IStaleJobRecoveryService
{
    Task<int> RecoverStaleJobsAsync(CancellationToken cancellationToken);
}
