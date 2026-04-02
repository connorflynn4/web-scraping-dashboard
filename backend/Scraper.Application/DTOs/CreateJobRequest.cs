using System.ComponentModel.DataAnnotations;

namespace Scraper.Application.DTOs;

public sealed class CreateJobRequest : IValidatableObject
{
    [Required]
    public Guid SourceId { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SourceId == Guid.Empty)
        {
            yield return new ValidationResult("SourceId is required.", new[] { nameof(SourceId) });
        }
    }
}
