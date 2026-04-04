using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scraper.Application.Interfaces;
using Scraper.Domain.Entities;
using Scraper.Domain.Enums;
using Scraper.Infrastructure.Persistence;

namespace Scraper.Infrastructure.Services;

public class PricingAnalysisSeedService : IPricingAnalysisSeedService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly AppDbContext _dbContext;
    private readonly ILogger<PricingAnalysisSeedService> _logger;

    public PricingAnalysisSeedService(
        AppDbContext dbContext,
        ILogger<PricingAnalysisSeedService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        if (!await _dbContext.Database.CanConnectAsync(cancellationToken))
        {
            return;
        }

        var seedFilePath = Path.Combine(AppContext.BaseDirectory, "SeedData", "pricing-analyses.seed.json");

        if (!File.Exists(seedFilePath))
        {
            _logger.LogWarning("Pricing analysis seed file was not found at {SeedFilePath}", seedFilePath);
            return;
        }

        var json = await File.ReadAllTextAsync(seedFilePath, cancellationToken);
        var seedAnalyses = JsonSerializer.Deserialize<List<PricingAnalysisSeedModel>>(json, JsonOptions) ?? new List<PricingAnalysisSeedModel>();

        if (seedAnalyses.Count == 0)
        {
            return;
        }

        foreach (var seedAnalysis in seedAnalyses)
        {
            var normalizedSlug = seedAnalysis.Slug.Trim().ToLowerInvariant();
            var now = DateTime.UtcNow;
            await _dbContext.PricingAnalyses
                .Where(analysis => analysis.Slug == normalizedSlug)
                .ExecuteDeleteAsync(cancellationToken);

            var analysis = new PricingAnalysis
            {
                Id = Guid.NewGuid(),
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            };

            analysis.Name = seedAnalysis.Name.Trim();
            analysis.Slug = normalizedSlug;
            analysis.Industry = seedAnalysis.Industry.Trim();
            analysis.Location = seedAnalysis.Location.Trim();
            analysis.Description = NormalizeOptional(seedAnalysis.Description);
            analysis.PromptTemplateKey = NormalizeOptional(seedAnalysis.PromptTemplateKey);
            analysis.PromptVariablesJson = NormalizeOptional(seedAnalysis.PromptVariablesJson);
            _dbContext.PricingAnalyses.Add(analysis);

            foreach (var (seedCompetitor, index) in seedAnalysis.Competitors.Select((competitor, index) => (competitor, index)))
            {
                var competitor = new PricingCompetitor
                {
                    Id = Guid.NewGuid(),
                    PricingAnalysisId = analysis.Id,
                    Name = seedCompetitor.Name.Trim(),
                    Location = seedCompetitor.Location.Trim(),
                    SourceUrl = seedCompetitor.Source.Trim(),
                    Notes = NormalizeOptional(seedCompetitor.Notes),
                    SortOrder = seedCompetitor.SortOrder ?? index
                };

                foreach (var seedEntry in seedCompetitor.Pricing)
                {
                    competitor.Entries.Add(new PricingEntry
                    {
                        Id = Guid.NewGuid(),
                        Service = seedEntry.Service.Trim(),
                        Price = seedEntry.Price,
                        Currency = seedEntry.Currency.Trim().ToUpperInvariant(),
                        BillingModel = ParseBillingModel(seedEntry.Billing),
                        IsStartingPrice = seedEntry.IsStartingPrice ?? (seedEntry.Note?.Contains("starting", StringComparison.OrdinalIgnoreCase) ?? false),
                        Note = NormalizeOptional(seedEntry.Note)
                    });
                }

                analysis.Competitors.Add(competitor);
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static PricingBillingModel ParseBillingModel(string? value)
    {
        var normalized = value?.Trim().ToLowerInvariant();

        return normalized switch
        {
            "monthly" => PricingBillingModel.Monthly,
            "hourly" => PricingBillingModel.Hourly,
            "addon" => PricingBillingModel.Addon,
            _ => PricingBillingModel.Project
        };
    }

    private static string? NormalizeOptional(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrWhiteSpace(trimmed) ? null : trimmed;
    }

    private sealed class PricingAnalysisSeedModel
    {
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? PromptTemplateKey { get; set; }
        public string? PromptVariablesJson { get; set; }
        public List<PricingCompetitorSeedModel> Competitors { get; set; } = new();
    }

    private sealed class PricingCompetitorSeedModel
    {
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public int? SortOrder { get; set; }
        public List<PricingEntrySeedModel> Pricing { get; set; } = new();
    }

    private sealed class PricingEntrySeedModel
    {
        public string Service { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string? Note { get; set; }
        public string? Billing { get; set; }
        public bool? IsStartingPrice { get; set; }
    }
}
