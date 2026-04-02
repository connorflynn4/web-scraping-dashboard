namespace Scraper.Application.Interfaces;

public interface IJobExecutor
{
    Task ExecuteAsync(Guid jobId, CancellationToken cancellationToken);
}
