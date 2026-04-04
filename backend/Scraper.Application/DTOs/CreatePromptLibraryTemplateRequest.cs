using System.ComponentModel.DataAnnotations;

namespace Scraper.Application.DTOs;

public sealed class CreatePromptLibraryTemplateRequest : IValidatableObject
{
    [Required]
    [StringLength(160)]
    public string Key { get; init; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Category { get; init; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; init; }

    [Required]
    [StringLength(12000)]
    public string TemplateBody { get; init; } = string.Empty;

    [Required]
    public string VariablesJson { get; init; } = "[]";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Key))
        {
            yield return new ValidationResult("Key is required.", new[] { nameof(Key) });
        }

        if (string.IsNullOrWhiteSpace(Name))
        {
            yield return new ValidationResult("Name is required.", new[] { nameof(Name) });
        }

        if (string.IsNullOrWhiteSpace(Category))
        {
            yield return new ValidationResult("Category is required.", new[] { nameof(Category) });
        }

        if (string.IsNullOrWhiteSpace(TemplateBody))
        {
            yield return new ValidationResult("Template body is required.", new[] { nameof(TemplateBody) });
        }

        if (string.IsNullOrWhiteSpace(VariablesJson))
        {
            yield return new ValidationResult("Variables JSON is required.", new[] { nameof(VariablesJson) });
        }
    }
}
