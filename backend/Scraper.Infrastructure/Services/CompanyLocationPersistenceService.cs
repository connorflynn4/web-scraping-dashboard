using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;
using Scraper.Domain.Entities;
using Scraper.Infrastructure.Persistence;

namespace Scraper.Infrastructure.Services;

public class CompanyLocationPersistenceService : ICompanyLocationPersistenceService
{
    private readonly AppDbContext _dbContext;

    public CompanyLocationPersistenceService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CompanyLocationPersistenceSummaryDto> UpsertSnapshotAsync(
        Company company,
        IReadOnlyList<ExtractedLocationRecord> records,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var projected = records
            .Select(record => new
            {
                Record = record,
                Hash = ComputeHash(company.Id, record)
            })
            .GroupBy(item => item.Hash, StringComparer.Ordinal)
            .Select(group => group.First())
            .ToList();

        var hashes = projected
            .Select(item => item.Hash)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        var existingLocations = await _dbContext.CompanyLocations
            .Where(location => location.CompanyId == company.Id)
            .ToListAsync(cancellationToken);

        var locationsByHash = existingLocations.ToDictionary(location => location.Hash, StringComparer.Ordinal);
        var knownHashes = new HashSet<string>(locationsByHash.Keys, StringComparer.Ordinal);
        var activeHashes = new HashSet<string>(hashes, StringComparer.Ordinal);
        var inserted = 0;
        var updated = 0;
        var deactivated = 0;

        foreach (var item in projected)
        {
            if (locationsByHash.TryGetValue(item.Hash, out var existingLocation))
            {
                Map(existingLocation, item.Record);
                existingLocation.IsActive = true;
                existingLocation.UpdatedAtUtc = now;
                updated++;
                continue;
            }

            if (!knownHashes.Add(item.Hash))
            {
                continue;
            }

            _dbContext.CompanyLocations.Add(new CompanyLocation
            {
                Id = Guid.NewGuid(),
                CompanyId = company.Id,
                ExternalId = item.Record.ExternalId,
                LocationName = item.Record.LocationName,
                Street = item.Record.Street,
                City = item.Record.City,
                Region = item.Record.Region,
                PostalCode = item.Record.PostalCode,
                Country = item.Record.Country,
                Phone = item.Record.Phone,
                HoursJson = item.Record.Hours,
                Latitude = item.Record.Latitude,
                Longitude = item.Record.Longitude,
                RawJson = string.IsNullOrWhiteSpace(item.Record.RawJson)
                    ? JsonSerializer.Serialize(item.Record)
                    : item.Record.RawJson,
                Hash = item.Hash,
                IsActive = true,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            });

            inserted++;
        }

        foreach (var existingLocation in existingLocations.Where(location => location.IsActive))
        {
            if (activeHashes.Contains(existingLocation.Hash))
            {
                continue;
            }

            existingLocation.IsActive = false;
            existingLocation.UpdatedAtUtc = now;
            deactivated++;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var activeLocationCount = await _dbContext.CompanyLocations.CountAsync(
            location => location.CompanyId == company.Id && location.IsActive,
            cancellationToken);

        return new CompanyLocationPersistenceSummaryDto(inserted, updated, deactivated, activeLocationCount);
    }

    private static void Map(CompanyLocation destination, ExtractedLocationRecord source)
    {
        destination.ExternalId = source.ExternalId;
        destination.LocationName = source.LocationName;
        destination.Street = source.Street;
        destination.City = source.City;
        destination.Region = source.Region;
        destination.PostalCode = source.PostalCode;
        destination.Country = source.Country;
        destination.Phone = source.Phone;
        destination.HoursJson = source.Hours;
        destination.Latitude = source.Latitude;
        destination.Longitude = source.Longitude;
        destination.RawJson = source.RawJson;
    }

    private static string ComputeHash(Guid companyId, ExtractedLocationRecord record)
    {
        var rawValue = string.Join(
            "|",
            companyId,
            Normalize(record.ExternalId),
            Normalize(record.LocationName),
            Normalize(record.Street),
            Normalize(record.City),
            Normalize(record.Region),
            Normalize(record.PostalCode),
            Normalize(record.Country),
            Normalize(record.Phone));

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawValue));
        return Convert.ToHexString(bytes);
    }

    private static string Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : value.Trim().ToUpperInvariant();
    }
}
