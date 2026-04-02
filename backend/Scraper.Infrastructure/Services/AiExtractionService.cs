using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;
using Scraper.Domain.Entities;
using Scraper.Infrastructure.Logging;
using Scraper.Infrastructure.Options;

namespace Scraper.Infrastructure.Services;

public class AiExtractionService : IAiExtractionService
{
    private readonly IPythonExtractionClient _pythonExtractionClient;
    private readonly IOptions<PythonExtractorOptions> _pythonExtractorOptions;
    private readonly ILogger<AiExtractionService> _logger;

    public AiExtractionService(
        IPythonExtractionClient pythonExtractionClient,
        IOptions<PythonExtractorOptions> pythonExtractorOptions,
        ILogger<AiExtractionService> logger)
    {
        _pythonExtractionClient = pythonExtractionClient;
        _pythonExtractorOptions = pythonExtractorOptions;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ExtractedLocationRecord>> ExtractAsync(
        Source source,
        ExtractionProfile extractionProfile,
        string html,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _pythonExtractionClient.ExtractLocationsAsync(
                new PythonExtractionRequestDto(
                    source.BaseUrl,
                    html,
                    extractionProfile.SchemaDefinitionJson,
                    extractionProfile.ExampleInput,
                    extractionProfile.ExampleOutput,
                    extractionProfile.PromptInstructions),
                cancellationToken);

            if (response.Locations.Count == 0)
            {
                return CreateFallbackRecord(source, "python-empty-response");
            }

            _logger.LogInformationSafe(
                "Python extractor completed for source {SourceId}. Provider={ProviderUsed}, UsedFallback={UsedFallback}, ExtractionMode={ExtractionMode}, LocationCount={LocationCount}.",
                source.Id,
                response.Diagnostics.ProviderUsed,
                response.UsedFallback,
                response.ExtractionMode,
                response.LocationCount);

            if (response.Diagnostics.WarningMessages.Count > 0)
            {
                _logger.LogWarningSafe(
                    "Python extractor returned warnings for source {SourceId}: {Warnings}",
                    source.Id,
                    string.Join(" | ", response.Diagnostics.WarningMessages));
            }

            return response.Locations
                .Select(location => new ExtractedLocationRecord(
                    ExternalId: location.ExternalId,
                    LocationName: location.Name,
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
                        location.Name,
                        location.Street,
                        location.City,
                        location.Region,
                        location.PostalCode,
                        location.Country,
                        location.Phone,
                        location.Hours,
                        location.Latitude,
                        location.Longitude,
                        location.ExternalId,
                        location.RawFragment,
                        response.UsedFallback,
                        response.ExtractionMode,
                        response.Diagnostics.ProviderUsed
                    })))
                .ToList();
        }
        catch (Exception exception) when (_pythonExtractorOptions.Value.EnableMockFallback)
        {
            _logger.LogWarningSafe(
                exception,
                "Python extractor call failed for source {SourceId}. Falling back to a mock AI record.",
                source.Id);

            return CreateFallbackRecord(source, "python-fallback");
        }
    }

    private static IReadOnlyList<ExtractedLocationRecord> CreateFallbackRecord(Source source, string reason)
    {
        var rawJson = JsonSerializer.Serialize(new
        {
            mode = "ai-fallback",
            reason,
            source = source.Name,
            sourceUrl = source.BaseUrl
        });

        return new[]
        {
            new ExtractedLocationRecord(
                ExternalId: $"{source.Id}:ai-fallback",
                LocationName: $"{source.Name} AI Location",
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
    }
}
