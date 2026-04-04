using System.Text.Json;
using Microsoft.Extensions.Logging;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;
using Scraper.Domain.Entities;
using Scraper.Infrastructure.Logging;

namespace Scraper.Infrastructure.Services;

public class CompanySyncExecutionService : ICompanySyncExecutionService
{
    private readonly IPythonExtractionClient _pythonExtractionClient;
    private readonly IResultPersistenceService _resultPersistenceService;
    private readonly ICompanyLocationPersistenceService _companyLocationPersistenceService;
    private readonly ILogger<CompanySyncExecutionService> _logger;

    public CompanySyncExecutionService(
        IPythonExtractionClient pythonExtractionClient,
        IResultPersistenceService resultPersistenceService,
        ICompanyLocationPersistenceService companyLocationPersistenceService,
        ILogger<CompanySyncExecutionService> logger)
    {
        _pythonExtractionClient = pythonExtractionClient;
        _resultPersistenceService = resultPersistenceService;
        _companyLocationPersistenceService = companyLocationPersistenceService;
        _logger = logger;
    }

    public async Task<CompanyLocationPersistenceSummaryDto> ExecuteAsync(
        ScrapeJob job,
        Company company,
        CancellationToken cancellationToken)
    {
        var response = await _pythonExtractionClient.SyncCompanyLocationsAsync(
            new PythonCompanySyncRequestDto(
                company.Id,
                company.Name,
                company.Slug,
                company.Website,
                company.AdapterKey,
                job.Source.BaseUrl),
            cancellationToken);

        if (response.LocationCount == 0)
        {
            throw new InvalidOperationException(
                $"Company sync for '{company.Name}' returned zero locations, so the current snapshot was not replaced.");
        }

        if (response.Diagnostics.WarningMessages.Count > 0)
        {
            _logger.LogWarningSafe(
                "Company adapter {AdapterKey} returned warnings for company {CompanyId}: {Warnings}",
                company.AdapterKey,
                company.Id,
                string.Join(" | ", response.Diagnostics.WarningMessages));
        }

        _logger.LogInformationSafe(
            "Company sync returned {LocationCount} locations for company {CompanyId}. Adapter={AdapterKey}, Provider={ProviderUsed}, UsedFallback={UsedFallback}.",
            response.LocationCount,
            company.Id,
            response.AdapterKey,
            response.Diagnostics.ProviderUsed,
            response.UsedFallback);

        var records = response.Locations
            .Select(location => new ExtractedLocationRecord(
                ExternalId: location.ExternalId,
                LocationName: location.LocationName,
                Street: location.Street,
                City: location.City,
                Region: location.Region,
                PostalCode: location.PostalCode,
                Country: location.Country,
                Phone: location.Phone,
                Hours: location.Hours,
                Latitude: location.Latitude,
                Longitude: location.Longitude,
                RawJson: JsonSerializer.Serialize(new
                {
                    location.ExternalId,
                    location.LocationName,
                    location.Street,
                    location.City,
                    location.Region,
                    location.PostalCode,
                    location.Country,
                    location.Phone,
                    location.Hours,
                    location.Latitude,
                    location.Longitude,
                    location.RawFragment,
                    response.AdapterKey,
                    response.UsedFallback,
                    response.SyncMode,
                    response.Diagnostics.ProviderUsed
                })))
            .ToList();

        await _resultPersistenceService.PersistAsync(job, records, cancellationToken);
        var summary = await _companyLocationPersistenceService.UpsertSnapshotAsync(company, records, cancellationToken);

        company.LastSyncedAtUtc = DateTime.UtcNow;
        company.LastSyncJobId = job.Id;

        return summary;
    }
}
