using Scraper.Application.Interfaces;

namespace Scraper.Infrastructure.External;

public class PlaywrightPageFetcher : IPageFetcher
{
    public Task<string> FetchAsync(string url, CancellationToken cancellationToken)
    {
        throw new NotSupportedException(
            "JS-rendered fetching is planned for a future phase. PlaywrightPageFetcher is scaffolded but not implemented yet.");
    }
}
