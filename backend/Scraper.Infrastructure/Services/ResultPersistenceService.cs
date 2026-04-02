using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;
using Scraper.Domain.Entities;
using Scraper.Infrastructure.Persistence;

namespace Scraper.Infrastructure.Services;

public class ResultPersistenceService : IResultPersistenceService
{
    private readonly AppDbContext _dbContext;

    public ResultPersistenceService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ResultPersistenceSummaryDto> PersistAsync(
        ScrapeJob job,
        IReadOnlyList<ExtractedLocationRecord> records,
        CancellationToken cancellationToken)
    {
        var totalExtracted = records.Count;
        if (totalExtracted == 0)
        {
            return new ResultPersistenceSummaryDto(0, 0, 0);
        }

        var projected = records
            .Select(record => new
            {
                Record = record,
                Hash = ComputeHash(job.SourceId, record)
            })
            .ToList();

        var candidateHashes = projected
            .Select(item => item.Hash)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        var existingHashes = await _dbContext.ScrapeResults
            .AsNoTracking()
            .Where(result => result.SourceId == job.SourceId && candidateHashes.Contains(result.Hash))
            .Select(result => result.Hash)
            .ToListAsync(cancellationToken);

        var knownHashes = new HashSet<string>(existingHashes, StringComparer.Ordinal);
        var inserted = 0;
        var skippedDuplicates = 0;

        foreach (var item in projected)
        {
            if (!knownHashes.Add(item.Hash))
            {
                skippedDuplicates++;
                continue;
            }

            _dbContext.ScrapeResults.Add(new ScrapeResult
            {
                Id = Guid.NewGuid(),
                JobId = job.Id,
                SourceId = job.SourceId,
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
                CreatedAtUtc = DateTime.UtcNow
            });

            inserted++;
        }

        if (inserted > 0)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return new ResultPersistenceSummaryDto(totalExtracted, inserted, skippedDuplicates);
    }

    private static string ComputeHash(Guid sourceId, ExtractedLocationRecord record)
    {
        var rawValue = string.Join(
            "|",
            sourceId,
            Normalize(record.ExternalId),
            Normalize(record.LocationName),
            Normalize(record.Street),
            Normalize(record.City),
            Normalize(record.Region),
            Normalize(record.PostalCode),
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
