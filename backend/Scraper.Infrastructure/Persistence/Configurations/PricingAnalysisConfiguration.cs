using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scraper.Domain.Entities;

namespace Scraper.Infrastructure.Persistence.Configurations;

public class PricingAnalysisConfiguration : IEntityTypeConfiguration<PricingAnalysis>
{
    public void Configure(EntityTypeBuilder<PricingAnalysis> builder)
    {
        builder.ToTable("PricingAnalyses");

        builder.HasKey(analysis => analysis.Id);

        builder.HasIndex(analysis => analysis.Slug)
            .IsUnique();

        builder.Property(analysis => analysis.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(analysis => analysis.Slug)
            .IsRequired()
            .HasMaxLength(160);

        builder.Property(analysis => analysis.Industry)
            .IsRequired()
            .HasMaxLength(160);

        builder.Property(analysis => analysis.Location)
            .IsRequired()
            .HasMaxLength(160);

        builder.Property(analysis => analysis.Description)
            .HasMaxLength(2000);

        builder.Property(analysis => analysis.PromptTemplateKey)
            .HasMaxLength(120);

        builder.Property(analysis => analysis.PromptVariablesJson)
            .HasColumnType("jsonb");

        builder.Property(analysis => analysis.ExtractionDateUtc);

        builder.Property(analysis => analysis.ExtractionNotesJson)
            .HasColumnType("jsonb");

        builder.Property(analysis => analysis.CreatedAtUtc)
            .IsRequired();

        builder.Property(analysis => analysis.UpdatedAtUtc)
            .IsRequired();

        builder.HasMany(analysis => analysis.Competitors)
            .WithOne(competitor => competitor.PricingAnalysis)
            .HasForeignKey(competitor => competitor.PricingAnalysisId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
