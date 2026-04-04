using Scraper.Application.DTOs;

namespace Scraper.Application.Interfaces;

public interface IPromptLibraryService
{
    Task<IReadOnlyList<PromptLibraryTemplateListItemDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<PromptLibraryTemplateDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<PromptLibraryTemplateDetailDto> CreateAsync(CreatePromptLibraryTemplateRequest request, CancellationToken cancellationToken);
    Task<PromptLibraryTemplateDetailDto?> UpdateAsync(Guid id, UpdatePromptLibraryTemplateRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
