namespace Scraper.Application.DTOs;

public sealed record PricingAnalysisDetailDto(
    Guid Id,
    string Name,
    string Slug,
    string Industry,
    string Location,
    string? Description,
    string? PromptTemplateKey,
    string? PromptVariablesJson,
    DateTime? ExtractionDateUtc,
    string? ExtractionNotesJson,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    PricingAnalysisStatsDto Stats,
    IReadOnlyList<PricingCompetitorDto> Competitors);
