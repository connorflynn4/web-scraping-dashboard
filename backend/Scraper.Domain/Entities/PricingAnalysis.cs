namespace Scraper.Domain.Entities;

public class PricingAnalysis
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Industry { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PromptTemplateKey { get; set; }
    public string? PromptVariablesJson { get; set; }
    public DateTime? ExtractionDateUtc { get; set; }
    public string? ExtractionNotesJson { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }

    public ICollection<PricingCompetitor> Competitors { get; set; } = new List<PricingCompetitor>();
}
