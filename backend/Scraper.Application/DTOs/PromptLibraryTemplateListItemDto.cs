namespace Scraper.Application.DTOs;

public sealed record PromptLibraryTemplateListItemDto(
    Guid Id,
    string Key,
    string Name,
    string Category,
    string? Description,
    bool IsSystem,
    DateTime UpdatedAtUtc);
