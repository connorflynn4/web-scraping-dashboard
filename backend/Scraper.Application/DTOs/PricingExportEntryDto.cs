namespace Scraper.Application.DTOs;

public sealed record PricingExportEntryDto(
    string Service,
    decimal Price,
    string Currency,
    string? Note,
    string? Billing);
