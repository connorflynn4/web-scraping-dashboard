using Scraper.Domain.Enums;

namespace Scraper.Domain.Entities;

public class PricingCompetitor
{
    public Guid Id { get; set; }
    public Guid PricingAnalysisId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string SourceUrl { get; set; } = string.Empty;
    public bool PricingVisible { get; set; }
    public PricingVisibilityType VisibilityType { get; set; }
    public PricingResearchModel PricingModel { get; set; }
    public decimal? PriceMin { get; set; }
    public decimal? PriceMax { get; set; }
    public PricingSourceType SourceType { get; set; }
    public PricingConfidenceLevel Confidence { get; set; }
    public PricingInferredTier? InferredTier { get; set; }
    public string? InferredEstimatedRangeJson { get; set; }
    public string? Notes { get; set; }
    public int SortOrder { get; set; }

    public PricingAnalysis PricingAnalysis { get; set; } = null!;
    public ICollection<PricingEntry> Entries { get; set; } = new List<PricingEntry>();
}
