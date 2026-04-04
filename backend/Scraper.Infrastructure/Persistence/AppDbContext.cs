using Microsoft.EntityFrameworkCore;
using Scraper.Domain.Entities;

namespace Scraper.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Source> Sources => Set<Source>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<CompanyLocation> CompanyLocations => Set<CompanyLocation>();
    public DbSet<PromptLibraryTemplate> PromptLibraryTemplates => Set<PromptLibraryTemplate>();
    public DbSet<PricingAnalysis> PricingAnalyses => Set<PricingAnalysis>();
    public DbSet<PricingCompetitor> PricingCompetitors => Set<PricingCompetitor>();
    public DbSet<PricingEntry> PricingEntries => Set<PricingEntry>();
    public DbSet<ExtractionProfile> ExtractionProfiles => Set<ExtractionProfile>();
    public DbSet<ScrapeJob> ScrapeJobs => Set<ScrapeJob>();
    public DbSet<ScrapeResult> ScrapeResults => Set<ScrapeResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
