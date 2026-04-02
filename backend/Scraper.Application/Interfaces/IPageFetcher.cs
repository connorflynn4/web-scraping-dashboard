namespace Scraper.Application.Interfaces;

public interface IPageFetcher
{
    Task<string> FetchAsync(string url, CancellationToken cancellationToken);
}
