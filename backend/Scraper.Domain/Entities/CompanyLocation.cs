namespace Scraper.Domain.Entities;

public class CompanyLocation
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string? ExternalId { get; set; }
    public string? LocationName { get; set; }
    public string? Street { get; set; }
    public string? City { get; set; }
    public string? Region { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
    public string? Phone { get; set; }
    public string? HoursJson { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? RawJson { get; set; }
    public string Hash { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }

    public Company Company { get; set; } = null!;
}
