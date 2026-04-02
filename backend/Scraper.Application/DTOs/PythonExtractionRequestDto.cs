namespace Scraper.Application.DTOs;

public sealed record PythonExtractionRequestDto(
    string SourceUrl,
    string Html,
    string SchemaDefinition,
    string? ExampleInput,
    string? ExampleOutput,
    string? PromptInstructions);
