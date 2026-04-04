namespace Scraper.Domain.Entities;

public class PricingCompetitor
{
    public Guid Id { get; set; }
    public Guid PricingAnalysisId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public int SortOrder { get; set; }

    public PricingAnalysis PricingAnalysis { get; set; } = null!;
    public ICollection<PricingEntry> Entries { get; set; } = new List<PricingEntry>();
}
