using Scraper.Application.DTOs;

namespace Scraper.Application.Interfaces;

public interface IPricingAnalysisService
{
    Task<IReadOnlyList<PricingAnalysisListItemDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<PricingAnalysisDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<PricingAnalysisDetailDto> CreateAsync(CreatePricingAnalysisRequest request, CancellationToken cancellationToken);
    Task<PricingAnalysisDetailDto?> UpdateAsync(Guid id, UpdatePricingAnalysisRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<PricingCompetitorDto?> CreateCompetitorAsync(Guid analysisId, CreatePricingCompetitorRequest request, CancellationToken cancellationToken);
    Task<PricingCompetitorDto?> UpdateCompetitorAsync(Guid competitorId, UpdatePricingCompetitorRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteCompetitorAsync(Guid competitorId, CancellationToken cancellationToken);
    Task<PricingEntryDto?> CreateEntryAsync(Guid competitorId, CreatePricingEntryRequest request, CancellationToken cancellationToken);
    Task<PricingEntryDto?> UpdateEntryAsync(Guid entryId, UpdatePricingEntryRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteEntryAsync(Guid entryId, CancellationToken cancellationToken);
    Task<IReadOnlyList<PricingExportCompetitorDto>?> ExportAsync(Guid analysisId, CancellationToken cancellationToken);
}
