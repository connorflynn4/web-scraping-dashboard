using Scraper.Application.DTOs;

namespace Scraper.Application.Interfaces;

public interface IPythonExtractionClient
{
    Task<PythonExtractionResponseDto> ExtractLocationsAsync(
        PythonExtractionRequestDto request,
        CancellationToken cancellationToken);

    Task<PythonCompanySyncResponseDto> SyncCompanyLocationsAsync(
        PythonCompanySyncRequestDto request,
        CancellationToken cancellationToken);
}
