using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed record PricingExportEntryDto(
    string Service,
    decimal? Price,
    string Currency,
    string? Source,
    PricingSourceType SourceType,
    PricingVisibilityType VisibilityType,
    bool IsInferred,
    string? Note,
    string? Billing);
