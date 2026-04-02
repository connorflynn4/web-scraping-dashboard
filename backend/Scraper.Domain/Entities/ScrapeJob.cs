using Scraper.Domain.Enums;

namespace Scraper.Domain.Entities;

public class ScrapeJob
{
    public Guid Id { get; set; }
    public Guid SourceId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public JobStatus Status { get; set; }
    public int AttemptCount { get; set; }
    public string TriggeredBy { get; set; } = string.Empty;
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? FinishedAtUtc { get; set; }
    public string? ErrorMessage { get; set; }

    public Source Source { get; set; } = null!;
    public ICollection<ScrapeResult> ScrapeResults { get; set; } = new List<ScrapeResult>();
}
