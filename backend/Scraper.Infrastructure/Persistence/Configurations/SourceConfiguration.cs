using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scraper.Domain.Entities;
using Scraper.Domain.Enums;
using Scraper.Infrastructure.Persistence.SeedData;

namespace Scraper.Infrastructure.Persistence.Configurations;

public class SourceConfiguration : IEntityTypeConfiguration<Source>
{
    public void Configure(EntityTypeBuilder<Source> builder)
    {
        builder.ToTable("Sources");

        builder.HasKey(source => source.Id);

        builder.Property(source => source.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(source => source.BaseUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(source => source.SourceType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(source => source.IsActive)
            .IsRequired();

        builder.Property(source => source.IsSystemManaged)
            .IsRequired();

        builder.Property(source => source.CreatedAtUtc)
            .IsRequired();

        builder.HasOne(source => source.ExtractionProfile)
            .WithOne(profile => profile.Source)
            .HasForeignKey<ExtractionProfile>(profile => profile.SourceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(source => source.ScrapeJobs)
            .WithOne(job => job.Source)
            .HasForeignKey(job => job.SourceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(source => source.ScrapeResults)
            .WithOne(result => result.Source)
            .HasForeignKey(result => result.SourceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(new Source
        {
            Id = DemoSeedData.SourceId,
            Name = DemoSeedData.SourceName,
            BaseUrl = DemoSeedData.BaseUrl,
            SourceType = SourceType.StaticHtml,
            IsActive = true,
            IsSystemManaged = false,
            CreatedAtUtc = DemoSeedData.CreatedAtUtc
        });
    }
}
