using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scraper.Domain.Entities;

namespace Scraper.Infrastructure.Persistence.Configurations;

public class ScrapeResultConfiguration : IEntityTypeConfiguration<ScrapeResult>
{
    public void Configure(EntityTypeBuilder<ScrapeResult> builder)
    {
        builder.ToTable("ScrapeResults");

        builder.HasKey(result => result.Id);

        builder.HasIndex(result => new { result.SourceId, result.CreatedAtUtc });
        builder.HasIndex(result => new { result.SourceId, result.Hash })
            .IsUnique();

        builder.Property(result => result.ExternalId)
            .HasMaxLength(200);

        builder.Property(result => result.LocationName)
            .HasMaxLength(300);

        builder.Property(result => result.Street)
            .HasMaxLength(300);

        builder.Property(result => result.City)
            .HasMaxLength(150);

        builder.Property(result => result.Region)
            .HasMaxLength(150);

        builder.Property(result => result.PostalCode)
            .HasMaxLength(50);

        builder.Property(result => result.Country)
            .HasMaxLength(150);

        builder.Property(result => result.Phone)
            .HasMaxLength(50);

        builder.Property(result => result.HoursJson)
            .HasColumnType("text");

        builder.Property(result => result.RawJson)
            .HasColumnType("text");

        builder.Property(result => result.Hash)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(result => result.CreatedAtUtc)
            .IsRequired();
    }
}
