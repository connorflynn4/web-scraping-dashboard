namespace Scraper.Application.DTOs;

public sealed record ToggleSourceResponseDto(
    Guid Id,
    bool IsActive);
