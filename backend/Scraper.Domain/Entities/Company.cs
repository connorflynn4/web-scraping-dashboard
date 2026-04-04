namespace Scraper.Domain.Entities;

public class Company
{
    public Guid Id { get; set; }
    public Guid SourceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Industry { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string AdapterKey { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? LastSyncedAtUtc { get; set; }
    public Guid? LastSyncJobId { get; set; }

    public Source Source { get; set; } = null!;
    public ICollection<CompanyLocation> Locations { get; set; } = new List<CompanyLocation>();
}
