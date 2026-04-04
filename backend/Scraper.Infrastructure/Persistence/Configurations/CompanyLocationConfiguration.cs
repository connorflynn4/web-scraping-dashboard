using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scraper.Domain.Entities;

namespace Scraper.Infrastructure.Persistence.Configurations;

public class CompanyLocationConfiguration : IEntityTypeConfiguration<CompanyLocation>
{
    public void Configure(EntityTypeBuilder<CompanyLocation> builder)
    {
        builder.ToTable("CompanyLocations");

        builder.HasKey(location => location.Id);

        builder.HasIndex(location => new { location.CompanyId, location.Hash })
            .IsUnique();

        builder.HasIndex(location => new { location.CompanyId, location.IsActive });

        builder.Property(location => location.ExternalId)
            .HasMaxLength(200);

        builder.Property(location => location.LocationName)
            .HasMaxLength(300);

        builder.Property(location => location.Street)
            .HasMaxLength(300);

        builder.Property(location => location.City)
            .HasMaxLength(150);

        builder.Property(location => location.Region)
            .HasMaxLength(150);

        builder.Property(location => location.PostalCode)
            .HasMaxLength(50);

        builder.Property(location => location.Country)
            .HasMaxLength(150);

        builder.Property(location => location.Phone)
            .HasMaxLength(50);

        builder.Property(location => location.HoursJson)
            .HasColumnType("text");

        builder.Property(location => location.RawJson)
            .HasColumnType("text");

        builder.Property(location => location.Hash)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(location => location.IsActive)
            .IsRequired();

        builder.Property(location => location.CreatedAtUtc)
            .IsRequired();

        builder.Property(location => location.UpdatedAtUtc)
            .IsRequired();
    }
}
