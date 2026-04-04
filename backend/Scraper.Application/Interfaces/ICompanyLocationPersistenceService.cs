using Scraper.Application.DTOs;
using Scraper.Domain.Entities;

namespace Scraper.Application.Interfaces;

public interface ICompanyLocationPersistenceService
{
    Task<CompanyLocationPersistenceSummaryDto> UpsertSnapshotAsync(
        Company company,
        IReadOnlyList<ExtractedLocationRecord> records,
        CancellationToken cancellationToken);
}
