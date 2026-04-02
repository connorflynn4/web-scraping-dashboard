using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed record ExtractionProfileDto(
    Guid Id,
    Guid SourceId,
    ExtractionMode Mode,
    SchemaType SchemaType,
    string SchemaDefinitionJson,
    string? ExampleInput,
    string? ExampleOutput,
    string? PromptInstructions,
    DateTime CreatedAtUtc);
