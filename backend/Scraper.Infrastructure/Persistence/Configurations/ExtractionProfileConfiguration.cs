using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scraper.Domain.Entities;
using Scraper.Domain.Enums;
using Scraper.Infrastructure.Persistence.SeedData;

namespace Scraper.Infrastructure.Persistence.Configurations;

public class ExtractionProfileConfiguration : IEntityTypeConfiguration<ExtractionProfile>
{
    public void Configure(EntityTypeBuilder<ExtractionProfile> builder)
    {
        builder.ToTable("ExtractionProfiles");

        builder.HasKey(profile => profile.Id);

        builder.HasIndex(profile => profile.SourceId)
            .IsUnique();

        builder.Property(profile => profile.Mode)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(profile => profile.SchemaType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(profile => profile.SchemaDefinitionJson)
            .IsRequired()
            .HasColumnType("text");

        builder.Property(profile => profile.ExampleInput)
            .HasColumnType("text");

        builder.Property(profile => profile.ExampleOutput)
            .HasColumnType("text");

        builder.Property(profile => profile.PromptInstructions)
            .HasColumnType("text");

        builder.Property(profile => profile.CreatedAtUtc)
            .IsRequired();

        builder.HasData(new ExtractionProfile
        {
            Id = DemoSeedData.ExtractionProfileId,
            SourceId = DemoSeedData.SourceId,
            Mode = ExtractionMode.Ai,
            SchemaType = SchemaType.Location,
            SchemaDefinitionJson = DemoSeedData.SchemaDefinitionJson,
            ExampleInput = DemoSeedData.ExampleInput,
            ExampleOutput = DemoSeedData.ExampleOutput,
            PromptInstructions = DemoSeedData.PromptInstructions,
            CreatedAtUtc = DemoSeedData.CreatedAtUtc
        });
    }
}
