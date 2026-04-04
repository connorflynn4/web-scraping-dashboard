using Scraper.Domain.Enums;

namespace Scraper.Domain.Entities;

public class Source
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public SourceType SourceType { get; set; }
    public bool IsActive { get; set; }
    public bool IsSystemManaged { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public Company? Company { get; set; }
    public ExtractionProfile? ExtractionProfile { get; set; }
    public ICollection<ScrapeJob> ScrapeJobs { get; set; } = new List<ScrapeJob>();
    public ICollection<ScrapeResult> ScrapeResults { get; set; } = new List<ScrapeResult>();
}
