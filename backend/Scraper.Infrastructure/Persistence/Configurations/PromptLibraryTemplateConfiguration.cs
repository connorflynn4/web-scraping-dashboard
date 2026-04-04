using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scraper.Domain.Entities;

namespace Scraper.Infrastructure.Persistence.Configurations;

public class PromptLibraryTemplateConfiguration : IEntityTypeConfiguration<PromptLibraryTemplate>
{
    public void Configure(EntityTypeBuilder<PromptLibraryTemplate> builder)
    {
        builder.ToTable("PromptLibraryTemplates");

        builder.HasKey(template => template.Id);

        builder.Property(template => template.Key)
            .HasMaxLength(160)
            .IsRequired();

        builder.Property(template => template.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(template => template.Category)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(template => template.Description)
            .HasMaxLength(2000);

        builder.Property(template => template.TemplateBody)
            .HasMaxLength(12000)
            .IsRequired();

        builder.Property(template => template.VariablesJson)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(template => template.IsSystem)
            .IsRequired();

        builder.Property(template => template.CreatedAtUtc)
            .IsRequired();

        builder.Property(template => template.UpdatedAtUtc)
            .IsRequired();

        builder.HasIndex(template => template.Key)
            .IsUnique();
    }
}
