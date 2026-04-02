using Scraper.Domain.Enums;

namespace Scraper.Application.Interfaces;

public interface IPageFetcherFactory
{
    IPageFetcher Create(SourceType sourceType);
}
