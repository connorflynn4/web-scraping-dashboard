namespace Scraper.Application.DTOs;

public sealed record PromptLibraryTemplateDetailDto(
    Guid Id,
    string Key,
    string Name,
    string Category,
    string? Description,
    string TemplateBody,
    string VariablesJson,
    bool IsSystem,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
