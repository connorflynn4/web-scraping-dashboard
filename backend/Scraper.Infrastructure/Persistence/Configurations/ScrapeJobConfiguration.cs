using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scraper.Domain.Entities;

namespace Scraper.Infrastructure.Persistence.Configurations;

public class ScrapeJobConfiguration : IEntityTypeConfiguration<ScrapeJob>
{
    public void Configure(EntityTypeBuilder<ScrapeJob> builder)
    {
        builder.ToTable("ScrapeJobs");

        builder.HasKey(job => job.Id);

        builder.HasIndex(job => job.Status);
        builder.HasIndex(job => job.SourceId);

        builder.Property(job => job.CreatedAtUtc)
            .IsRequired();

        builder.Property(job => job.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(job => job.AttemptCount)
            .IsRequired();

        builder.Property(job => job.TriggeredBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(job => job.ErrorMessage)
            .HasMaxLength(4000);

        builder.HasMany(job => job.ScrapeResults)
            .WithOne(result => result.Job)
            .HasForeignKey(result => result.JobId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
