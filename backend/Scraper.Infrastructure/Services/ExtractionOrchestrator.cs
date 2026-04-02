using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;
using Scraper.Domain.Entities;
using Scraper.Domain.Enums;

namespace Scraper.Infrastructure.Services;

public class ExtractionOrchestrator : IExtractionOrchestrator
{
    private readonly IDeterministicExtractionService _deterministicExtractionService;
    private readonly IAiExtractionService _aiExtractionService;

    public ExtractionOrchestrator(
        IDeterministicExtractionService deterministicExtractionService,
        IAiExtractionService aiExtractionService)
    {
        _deterministicExtractionService = deterministicExtractionService;
        _aiExtractionService = aiExtractionService;
    }

    public async Task<IReadOnlyList<ExtractedLocationRecord>> ExtractAsync(
        Source source,
        ExtractionProfile extractionProfile,
        string html,
        CancellationToken cancellationToken)
    {
        return extractionProfile.Mode switch
        {
            ExtractionMode.Deterministic => await _deterministicExtractionService.ExtractAsync(
                source,
                extractionProfile,
                html,
                cancellationToken),
            ExtractionMode.Ai => await _aiExtractionService.ExtractAsync(
                source,
                extractionProfile,
                html,
                cancellationToken),
            ExtractionMode.Hybrid => await ExtractHybridAsync(source, extractionProfile, html, cancellationToken),
            _ => throw new NotSupportedException(
                $"Extraction mode '{extractionProfile.Mode}' is not supported.")
        };
    }

    private async Task<IReadOnlyList<ExtractedLocationRecord>> ExtractHybridAsync(
        Source source,
        ExtractionProfile extractionProfile,
        string html,
        CancellationToken cancellationToken)
    {
        var deterministicResults = await _deterministicExtractionService.ExtractAsync(
            source,
            extractionProfile,
            html,
            cancellationToken);

        if (deterministicResults.Count == 0)
        {
            return await _aiExtractionService.ExtractAsync(source, extractionProfile, html, cancellationToken);
        }

        var onlyPlaceholderResults = deterministicResults.All(result =>
            result.RawJson?.Contains("deterministic-placeholder", StringComparison.OrdinalIgnoreCase) == true);

        var hasUsefulDeterministicResults = deterministicResults.Any(result =>
            !string.IsNullOrWhiteSpace(result.Street) ||
            !string.IsNullOrWhiteSpace(result.City) ||
            !string.IsNullOrWhiteSpace(result.Phone) ||
            !string.IsNullOrWhiteSpace(result.ExternalId));

        if (hasUsefulDeterministicResults && !onlyPlaceholderResults)
        {
            return deterministicResults;
        }

        var aiResults = await _aiExtractionService.ExtractAsync(source, extractionProfile, html, cancellationToken);
        return aiResults.Count > 0 ? aiResults : deterministicResults;
    }
}
