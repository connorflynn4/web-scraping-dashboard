using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scraper.Domain.Entities;
using Scraper.Domain.Enums;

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

        builder.Property(competitor => competitor.Website)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(competitor => competitor.Location)
            .IsRequired()
            .HasMaxLength(160);

        builder.Property(competitor => competitor.SourceUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(competitor => competitor.PricingVisible)
            .IsRequired();

        builder.Property(competitor => competitor.VisibilityType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(competitor => competitor.PricingModel)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(competitor => competitor.PriceMin)
            .HasPrecision(12, 2);

        builder.Property(competitor => competitor.PriceMax)
            .HasPrecision(12, 2);

        builder.Property(competitor => competitor.SourceType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(competitor => competitor.Confidence)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(competitor => competitor.InferredTier)
            .HasConversion<string>()
            .HasMaxLength(16);

        builder.Property(competitor => competitor.InferredEstimatedRangeJson)
            .HasColumnType("jsonb");

        builder.Property(competitor => competitor.Notes)
            .HasMaxLength(4000);

        builder.Property(competitor => competitor.SortOrder)
            .IsRequired();

        builder.HasMany(competitor => competitor.Entries)
            .WithOne(entry => entry.PricingCompetitor)
            .HasForeignKey(entry => entry.PricingCompetitorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
