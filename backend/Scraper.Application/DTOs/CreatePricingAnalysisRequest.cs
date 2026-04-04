using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json;

namespace Scraper.Application.DTOs;

public sealed class CreatePricingAnalysisRequest : IValidatableObject
{
    [Required]
    [StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [StringLength(160)]
    public string Slug { get; init; } = string.Empty;

    [Required]
    [StringLength(160)]
    public string Industry { get; init; } = string.Empty;

    [Required]
    [StringLength(160)]
    public string Location { get; init; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; init; }

    [StringLength(120)]
    public string? PromptTemplateKey { get; init; }

    public DateTime? ExtractionDateUtc { get; init; }

    public string? ExtractionNotesJson { get; init; }

    public string? PromptVariablesJson { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            yield return new ValidationResult("Name is required.", new[] { nameof(Name) });
        }

        if (string.IsNullOrWhiteSpace(Slug))
        {
            yield return new ValidationResult("Slug is required.", new[] { nameof(Slug) });
        }
        else if (!Slug.All(character => char.IsLower(character) || char.IsDigit(character) || character == '-'))
        {
            yield return new ValidationResult(
                "Slug must use lowercase letters, numbers, and hyphens only.",
                new[] { nameof(Slug) });
        }

        if (string.IsNullOrWhiteSpace(Industry))
        {
            yield return new ValidationResult("Industry is required.", new[] { nameof(Industry) });
        }

        if (string.IsNullOrWhiteSpace(Location))
        {
            yield return new ValidationResult("Location is required.", new[] { nameof(Location) });
        }

        if (!string.IsNullOrWhiteSpace(PromptVariablesJson) && !IsValidJson(PromptVariablesJson))
        {
            yield return new ValidationResult("PromptVariablesJson must be valid JSON.", new[] { nameof(PromptVariablesJson) });
        }

        if (!string.IsNullOrWhiteSpace(ExtractionNotesJson) && !IsValidJson(ExtractionNotesJson))
        {
            yield return new ValidationResult("ExtractionNotesJson must be valid JSON.", new[] { nameof(ExtractionNotesJson) });
        }
    }

    private static bool IsValidJson(string value)
    {
        var bytes = Encoding.UTF8.GetBytes(value);
        var reader = new Utf8JsonReader(bytes);

        try
        {
            using var _ = JsonDocument.ParseValue(ref reader);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
