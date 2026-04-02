using Scraper.Application.Interfaces;
using Scraper.Domain.Enums;

namespace Scraper.Infrastructure.External;

public class PageFetcherFactory : IPageFetcherFactory
{
    private readonly HttpClientPageFetcher _httpClientPageFetcher;
    private readonly PlaywrightPageFetcher _playwrightPageFetcher;

    public PageFetcherFactory(
        HttpClientPageFetcher httpClientPageFetcher,
        PlaywrightPageFetcher playwrightPageFetcher)
    {
        _httpClientPageFetcher = httpClientPageFetcher;
        _playwrightPageFetcher = playwrightPageFetcher;
    }

    public IPageFetcher Create(SourceType sourceType)
    {
        return sourceType switch
        {
            SourceType.StaticHtml => _httpClientPageFetcher,
            SourceType.ApiDriven => _httpClientPageFetcher,
            SourceType.JsRendered => _playwrightPageFetcher,
            _ => throw new NotSupportedException($"Source type '{sourceType}' is not supported.")
        };
    }
}
