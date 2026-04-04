namespace Scraper.Application.DTOs;

public sealed record ToggleCompanyResponseDto(
    Guid Id,
    bool IsActive);
