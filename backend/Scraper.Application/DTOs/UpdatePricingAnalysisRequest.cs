using System.ComponentModel.DataAnnotations;

namespace Scraper.Application.DTOs;

public sealed class UpdatePricingAnalysisRequest : IValidatableObject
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
        foreach (var validationResult in new CreatePricingAnalysisRequest
                 {
                     Name = Name,
                     Slug = Slug,
                     Industry = Industry,
                     Location = Location,
                     Description = Description,
                     PromptTemplateKey = PromptTemplateKey,
                     ExtractionDateUtc = ExtractionDateUtc,
                     ExtractionNotesJson = ExtractionNotesJson,
                     PromptVariablesJson = PromptVariablesJson
                 }.Validate(validationContext))
        {
            yield return validationResult;
        }
    }
}
