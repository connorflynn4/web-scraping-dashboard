using Scraper.Application.DTOs;
using Scraper.Domain.Entities;

namespace Scraper.Application.Interfaces;

public interface IResultPersistenceService
{
    Task<ResultPersistenceSummaryDto> PersistAsync(
        ScrapeJob job,
        IReadOnlyList<ExtractedLocationRecord> records,
        CancellationToken cancellationToken);
}
