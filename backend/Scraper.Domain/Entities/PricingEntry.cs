using Scraper.Domain.Enums;

namespace Scraper.Domain.Entities;

public class PricingEntry
{
    public Guid Id { get; set; }
    public Guid PricingCompetitorId { get; set; }
    public string Service { get; set; } = string.Empty;
    public decimal? Price { get; set; }
    public string Currency { get; set; } = string.Empty;
    public PricingBillingModel BillingModel { get; set; }
    public bool IsStartingPrice { get; set; }
    public string? SourceUrl { get; set; }
    public PricingSourceType SourceType { get; set; }
    public PricingVisibilityType VisibilityType { get; set; }
    public bool IsInferred { get; set; }
    public string? Note { get; set; }

    public PricingCompetitor PricingCompetitor { get; set; } = null!;
}
