using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scraper.Domain.Entities;

namespace Scraper.Infrastructure.Persistence.Configurations;

public class PricingCompetitorConfiguration : IEntityTypeConfiguration<PricingCompetitor>
{
    public void Configure(EntityTypeBuilder<PricingCompetitor> builder)
    {
        builder.ToTable("PricingCompetitors");

        builder.HasKey(competitor => competitor.Id);

        builder.HasIndex(competitor => competitor.PricingAnalysisId);

        builder.Property(competitor => competitor.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(competitor => competitor.Location)
            .IsRequired()
            .HasMaxLength(160);

        builder.Property(competitor => competitor.SourceUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(competitor => competitor.Notes)
            .HasMaxLength(2000);

        builder.Property(competitor => competitor.SortOrder)
            .IsRequired();

        builder.HasMany(competitor => competitor.Entries)
            .WithOne(entry => entry.PricingCompetitor)
            .HasForeignKey(entry => entry.PricingCompetitorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
