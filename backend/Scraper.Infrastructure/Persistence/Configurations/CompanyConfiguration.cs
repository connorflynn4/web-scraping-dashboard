using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scraper.Domain.Entities;

namespace Scraper.Infrastructure.Persistence.Configurations;

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("Companies");

        builder.HasKey(company => company.Id);

        builder.HasIndex(company => company.Slug)
            .IsUnique();

        builder.HasIndex(company => company.SourceId)
            .IsUnique();

        builder.Property(company => company.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(company => company.Industry)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(company => company.Slug)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(company => company.Website)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(company => company.AdapterKey)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(company => company.IsActive)
            .IsRequired();

        builder.Property(company => company.CreatedAtUtc)
            .IsRequired();

        builder.HasOne(company => company.Source)
            .WithOne(source => source.Company)
            .HasForeignKey<Company>(company => company.SourceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(company => company.Locations)
            .WithOne(location => location.Company)
            .HasForeignKey(location => location.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
