using System.Text.Json;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;
using Scraper.Domain.Entities;

namespace Scraper.Infrastructure.Services;

public class DeterministicExtractionService : IDeterministicExtractionService
{
    public Task<IReadOnlyList<ExtractedLocationRecord>> ExtractAsync(
        Source source,
        ExtractionProfile extractionProfile,
        string html,
        CancellationToken cancellationToken)
    {
        // Placeholder extraction keeps the end-to-end pipeline demonstrable until site-specific parsers are added.
        var rawJson = JsonSerializer.Serialize(new
        {
            mode = "deterministic-placeholder",
            source = source.Name,
            sourceUrl = source.BaseUrl,
            htmlLength = html.Length,
            schemaType = extractionProfile.SchemaType.ToString()
        });

        IReadOnlyList<ExtractedLocationRecord> records = new[]
        {
            new ExtractedLocationRecord(
                ExternalId: $"{source.Id}:main",
                LocationName: $"{source.Name} Main Location",
                Street: null,
                City: null,
                Region: null,
                PostalCode: null,
                Country: null,
                Phone: null,
                Hours: null,
                Latitude: null,
                Longitude: null,
                RawJson: rawJson)
        };

        return Task.FromResult(records);
    }
}
