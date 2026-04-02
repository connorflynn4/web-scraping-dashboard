using Scraper.Application.DTOs;
using Scraper.Domain.Entities;

namespace Scraper.Application.Interfaces;

public interface IAiExtractionService
{
    Task<IReadOnlyList<ExtractedLocationRecord>> ExtractAsync(
        Source source,
        ExtractionProfile extractionProfile,
        string html,
        CancellationToken cancellationToken);
}
