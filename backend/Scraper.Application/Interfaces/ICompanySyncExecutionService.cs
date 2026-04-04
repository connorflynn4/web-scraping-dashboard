using Scraper.Application.DTOs;
using Scraper.Domain.Entities;

namespace Scraper.Application.Interfaces;

public interface ICompanySyncExecutionService
{
    Task<CompanyLocationPersistenceSummaryDto> ExecuteAsync(
        ScrapeJob job,
        Company company,
        CancellationToken cancellationToken);
}
