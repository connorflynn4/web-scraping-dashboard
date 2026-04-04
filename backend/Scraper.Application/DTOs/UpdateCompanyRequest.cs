using System.ComponentModel.DataAnnotations;

namespace Scraper.Application.DTOs;

public sealed class UpdateCompanyRequest : IValidatableObject
{
    [Required]
    [StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Industry { get; init; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Slug { get; init; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Website { get; init; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string AdapterKey { get; init; } = string.Empty;

    public bool IsActive { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var validationResult in new CreateCompanyRequest
                 {
                     Name = Name,
                     Industry = Industry,
                     Slug = Slug,
                     Website = Website,
                     AdapterKey = AdapterKey,
                     IsActive = IsActive
                 }.Validate(validationContext))
        {
            yield return validationResult;
        }
    }
}
