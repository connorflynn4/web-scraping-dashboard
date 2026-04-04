using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scraper.Domain.Entities;

namespace Scraper.Infrastructure.Persistence.Configurations;

public class PricingEntryConfiguration : IEntityTypeConfiguration<PricingEntry>
{
    public void Configure(EntityTypeBuilder<PricingEntry> builder)
    {
        builder.ToTable("PricingEntries");

        builder.HasKey(entry => entry.Id);

        builder.HasIndex(entry => entry.PricingCompetitorId);

        builder.Property(entry => entry.Service)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(entry => entry.Price)
            .HasPrecision(12, 2);

        builder.Property(entry => entry.Currency)
            .IsRequired()
            .HasMaxLength(8);

        builder.Property(entry => entry.BillingModel)
            .IsRequired();

        builder.Property(entry => entry.IsStartingPrice)
            .IsRequired();

        builder.Property(entry => entry.SourceUrl)
            .HasMaxLength(1000);

        builder.Property(entry => entry.SourceType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(entry => entry.VisibilityType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(entry => entry.IsInferred)
            .IsRequired();

        builder.Property(entry => entry.Note)
            .HasMaxLength(2000);
    }
}
