using System.ComponentModel.DataAnnotations;

namespace Scraper.Application.DTOs;

public sealed class UpdatePricingCompetitorRequest : IValidatableObject
{
    [Required]
    [StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [StringLength(160)]
    public string Location { get; init; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string SourceUrl { get; init; } = string.Empty;

    [StringLength(2000)]
    public string? Notes { get; init; }

    public int SortOrder { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var validationResult in new CreatePricingCompetitorRequest
                 {
                     Name = Name,
                     Location = Location,
                     SourceUrl = SourceUrl,
                     Notes = Notes,
                     SortOrder = SortOrder
                 }.Validate(validationContext))
        {
            yield return validationResult;
        }
    }
}
