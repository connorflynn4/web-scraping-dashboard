using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Scraper.Domain.Enums;

namespace Scraper.Application.DTOs;

public sealed class CreateSourceRequest : IValidatableObject
{
    [Required]
    [StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string BaseUrl { get; init; } = string.Empty;

    public SourceType SourceType { get; init; }

    public bool IsActive { get; init; } = true;

    public ExtractionMode ExtractionMode { get; init; }

    public SchemaType SchemaType { get; init; }

    [Required]
    public string SchemaDefinitionJson { get; init; } = string.Empty;

    public string? ExampleInput { get; init; }

    public string? ExampleOutput { get; init; }

    public string? PromptInstructions { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            yield return new ValidationResult("Name is required.", new[] { nameof(Name) });
        }

        if (string.IsNullOrWhiteSpace(BaseUrl))
        {
            yield return new ValidationResult("BaseUrl is required.", new[] { nameof(BaseUrl) });
        }
        else if (!Uri.TryCreate(BaseUrl, UriKind.Absolute, out _))
        {
            yield return new ValidationResult("BaseUrl must be a valid absolute URL.", new[] { nameof(BaseUrl) });
        }

        if (!Enum.IsDefined(SourceType))
        {
            yield return new ValidationResult("SourceType is invalid.", new[] { nameof(SourceType) });
        }

        if (!Enum.IsDefined(ExtractionMode))
        {
            yield return new ValidationResult("ExtractionMode is invalid.", new[] { nameof(ExtractionMode) });
        }

        if (!Enum.IsDefined(SchemaType))
        {
            yield return new ValidationResult("SchemaType is invalid.", new[] { nameof(SchemaType) });
        }

        if (string.IsNullOrWhiteSpace(SchemaDefinitionJson))
        {
            yield return new ValidationResult("SchemaDefinitionJson is required.", new[] { nameof(SchemaDefinitionJson) });
        }
        else if (!IsValidJson(SchemaDefinitionJson))
        {
            yield return new ValidationResult(
                "SchemaDefinitionJson must contain valid JSON.",
                new[] { nameof(SchemaDefinitionJson) });
        }
    }

    private static bool IsValidJson(string value)
    {
        try
        {
            using var _ = JsonDocument.Parse(value);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
