using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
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
        var seedAnalyses = DeserializeSeedAnalyses(json);

        if (seedAnalyses.Count == 0)
        {
            return;
        }

        foreach (var seedAnalysis in seedAnalyses)
        {
            var normalizedSlug = BuildSeedSlug(seedAnalysis);
            var now = DateTime.UtcNow;

            await _dbContext.PricingAnalyses
                .Where(analysis => analysis.Slug == normalizedSlug)
                .ExecuteDeleteAsync(cancellationToken);

            var analysis = new PricingAnalysis
            {
                Id = Guid.NewGuid(),
                Name = BuildSeedName(seedAnalysis),
                Slug = normalizedSlug,
                Industry = seedAnalysis.Industry.Trim(),
                Location = seedAnalysis.Location.Trim(),
                Description = NormalizeOptional(seedAnalysis.Description)
                    ?? $"Seeded competitor pricing dataset for {seedAnalysis.Industry.Trim()} in {seedAnalysis.Location.Trim()}.",
                PromptTemplateKey = NormalizeOptional(seedAnalysis.PromptTemplateKey),
                PromptVariablesJson = NormalizeOptional(seedAnalysis.PromptVariablesJson),
                ExtractionDateUtc = NormalizeUtc(seedAnalysis.ExtractionDateUtc),
                ExtractionNotesJson = BuildJson(seedAnalysis.ExtractionNotes),
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            };

            _dbContext.PricingAnalyses.Add(analysis);

            foreach (var (seedCompetitor, index) in GetCompetitors(seedAnalysis).Select((competitor, index) => (competitor, index)))
            {
                var competitor = new PricingCompetitor
                {
                    Id = Guid.NewGuid(),
                    PricingAnalysisId = analysis.Id,
                    Name = seedCompetitor.Name.Trim(),
                    Website = CanonicalizeUrl(seedCompetitor.Website)
                        ?? CanonicalizeUrl(seedCompetitor.Source)
                        ?? string.Empty,
                    Location = seedCompetitor.Location.Trim(),
                    SourceUrl = CanonicalizeUrl(seedCompetitor.Source)
                        ?? CanonicalizeUrl(seedCompetitor.Website)
                        ?? string.Empty,
                    PricingVisible = seedCompetitor.PricingVisible,
                    VisibilityType = ParseVisibilityType(seedCompetitor.VisibilityType),
                    PricingModel = ParsePricingModel(seedCompetitor.PricingModel),
                    PriceMin = seedCompetitor.PriceMin,
                    PriceMax = seedCompetitor.PriceMax,
                    SourceType = ParseSourceType(seedCompetitor.SourceType),
                    Confidence = ParseConfidence(seedCompetitor.Confidence),
                    InferredTier = ParseInferredTier(seedCompetitor.Inferred?.Tier),
                    InferredEstimatedRangeJson = BuildEstimatedRangeJson(seedCompetitor.Inferred?.EstimatedRange),
                    Notes = BuildCompetitorNotes(seedCompetitor),
                    SortOrder = seedCompetitor.SortOrder ?? index
                };

                foreach (var seedEntry in seedCompetitor.Pricing)
                {
                    competitor.Entries.Add(new PricingEntry
                    {
                        Id = Guid.NewGuid(),
                        Service = NormalizeOptional(seedEntry.Service)
                            ?? NormalizeOptional(seedEntry.Tier)
                            ?? "Unspecified service",
                        Price = seedEntry.Price,
                        Currency = seedEntry.Currency.Trim().ToUpperInvariant(),
                        BillingModel = ParseBillingModel(seedEntry.Billing),
                        IsStartingPrice = seedEntry.IsStartingPrice
                            ?? (seedEntry.Note?.Contains("starting", StringComparison.OrdinalIgnoreCase) ?? false),
                        SourceUrl = CanonicalizeUrl(seedEntry.Source),
                        SourceType = ParseSourceType(seedEntry.SourceType),
                        VisibilityType = ParseVisibilityType(seedEntry.VisibilityType ?? seedCompetitor.VisibilityType),
                        IsInferred = seedEntry.Inferred ?? false,
                        Note = NormalizeOptional(seedEntry.Note)
                    });
                }

                analysis.Competitors.Add(competitor);
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static IEnumerable<PricingCompetitorSeedModel> GetCompetitors(PricingAnalysisSeedModel seedAnalysis) =>
        seedAnalysis.Competitors.Count > 0 ? seedAnalysis.Competitors : seedAnalysis.Companies;

    private static List<PricingAnalysisSeedModel> DeserializeSeedAnalyses(string json)
    {
        using var document = JsonDocument.Parse(json);

        return document.RootElement.ValueKind switch
        {
            JsonValueKind.Array => JsonSerializer.Deserialize<List<PricingAnalysisSeedModel>>(json, JsonOptions) ?? new List<PricingAnalysisSeedModel>(),
            JsonValueKind.Object => JsonSerializer.Deserialize<PricingAnalysisSeedModel>(json, JsonOptions) is { } single
                ? new List<PricingAnalysisSeedModel> { single }
                : new List<PricingAnalysisSeedModel>(),
            _ => new List<PricingAnalysisSeedModel>()
        };
    }

    private static string BuildSeedName(PricingAnalysisSeedModel seedAnalysis) =>
        NormalizeOptional(seedAnalysis.Name)
        ?? $"{seedAnalysis.Industry.Trim()} providers in {seedAnalysis.Location.Trim()}";

    private static string BuildSeedSlug(PricingAnalysisSeedModel seedAnalysis)
    {
        var source = NormalizeOptional(seedAnalysis.Slug)
            ?? $"{seedAnalysis.Industry.Trim()}-{seedAnalysis.Location.Trim()}";

        var slug = new string(source
            .Trim()
            .ToLowerInvariant()
            .Select(character => char.IsLetterOrDigit(character) ? character : '-')
            .ToArray());

        while (slug.Contains("--", StringComparison.Ordinal))
        {
            slug = slug.Replace("--", "-", StringComparison.Ordinal);
        }

        return slug.Trim('-');
    }

    private static PricingBillingModel ParseBillingModel(string? value)
    {
        var normalized = value?.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(normalized))
        {
            return PricingBillingModel.Project;
        }

        if (normalized.Contains("per unit", StringComparison.Ordinal)
            || normalized.Contains("per-unit", StringComparison.Ordinal))
        {
            return PricingBillingModel.PerUnit;
        }

        return normalized switch
        {
            "monthly" => PricingBillingModel.Monthly,
            "hourly" => PricingBillingModel.Hourly,
            "addon" => PricingBillingModel.Addon,
            "per_unit" or "perunit" or "per-unit" => PricingBillingModel.PerUnit,
            _ => PricingBillingModel.Project
        };
    }

    private static PricingVisibilityType ParseVisibilityType(string? value)
    {
        var normalized = value?.Trim().ToLowerInvariant();

        return normalized switch
        {
            "nav_visible" or "navvisible" => PricingVisibilityType.NavVisible,
            "hidden_page" or "hiddenpage" => PricingVisibilityType.HiddenPage,
            "not_found" or "notfound" => PricingVisibilityType.NotFound,
            _ => PricingVisibilityType.PageVisible
        };
    }

    private static PricingResearchModel ParsePricingModel(string? value)
    {
        var normalized = value?.Trim().ToLowerInvariant();

        return normalized switch
        {
            "starting_at" or "startingat" => PricingResearchModel.StartingAt,
            "range" => PricingResearchModel.Range,
            "custom_quote" or "customquote" => PricingResearchModel.CustomQuote,
            _ => PricingResearchModel.Fixed
        };
    }

    private static PricingSourceType ParseSourceType(string? value)
    {
        var normalized = value?.Trim().ToLowerInvariant();

        return normalized switch
        {
            "third_party" or "thirdparty" => PricingSourceType.ThirdParty,
            "inferred_only" or "inferredonly" => PricingSourceType.InferredOnly,
            _ => PricingSourceType.FirstParty
        };
    }

    private static PricingConfidenceLevel ParseConfidence(string? value)
    {
        var normalized = value?.Trim().ToLowerInvariant();

        return normalized switch
        {
            "medium" => PricingConfidenceLevel.Medium,
            "low" => PricingConfidenceLevel.Low,
            _ => PricingConfidenceLevel.High
        };
    }

    private static PricingInferredTier? ParseInferredTier(string? value)
    {
        var normalized = value?.Trim().ToLowerInvariant();

        return normalized switch
        {
            "low" or "budget" => PricingInferredTier.Low,
            "mid" or "mid-range" or "midrange" => PricingInferredTier.Mid,
            "high" or "premium" or "mid-to-premium" or "midt premium" => PricingInferredTier.High,
            _ => null
        };
    }

    private static string? BuildEstimatedRangeJson(JsonElement? estimatedRange)
    {
        if (estimatedRange is null || estimatedRange.Value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return null;
        }

        return estimatedRange.Value.GetRawText();
    }

    private static string? BuildJson(JsonElement? element)
    {
        if (element is null || element.Value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return null;
        }

        return element.Value.GetRawText();
    }

    private static string? BuildCompetitorNotes(PricingCompetitorSeedModel seedCompetitor)
    {
        var parts = new List<string>();

        if (!string.IsNullOrWhiteSpace(seedCompetitor.Notes))
        {
            parts.Add(seedCompetitor.Notes.Trim());
        }

        if (!string.IsNullOrWhiteSpace(seedCompetitor.PricingGaps))
        {
            parts.Add($"Pricing gaps: {seedCompetitor.PricingGaps.Trim()}");
        }

        if (!string.IsNullOrWhiteSpace(seedCompetitor.Caution))
        {
            parts.Add($"Caution: {seedCompetitor.Caution.Trim()}");
        }

        var inferredRangeSummary = BuildInferredRangeSummary(seedCompetitor.Inferred?.EstimatedRange);
        if (!string.IsNullOrWhiteSpace(inferredRangeSummary))
        {
            parts.Add($"Inferred range: {inferredRangeSummary}");
        }

        if (seedCompetitor.ThirdPartyFallback is not null)
        {
            var fallback = $"Third-party fallback source: {seedCompetitor.ThirdPartyFallback.Source}";

            if (!string.IsNullOrWhiteSpace(seedCompetitor.ThirdPartyFallback.HourlyRateRange))
            {
                fallback += $"; hourly_rate_range={seedCompetitor.ThirdPartyFallback.HourlyRateRange}";
            }

            if (!string.IsNullOrWhiteSpace(seedCompetitor.ThirdPartyFallback.MinProjectSize))
            {
                fallback += $"; min_project_size={seedCompetitor.ThirdPartyFallback.MinProjectSize}";
            }

            if (!string.IsNullOrWhiteSpace(seedCompetitor.ThirdPartyFallback.Confidence))
            {
                fallback += $"; confidence={seedCompetitor.ThirdPartyFallback.Confidence}";
            }

            parts.Add(fallback);
        }

        return parts.Count == 0 ? null : string.Join(" ", parts);
    }

    private static string? NormalizeOptional(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrWhiteSpace(trimmed) ? null : trimmed;
    }

    private static DateTime? NormalizeUtc(DateTime? value)
    {
        if (!value.HasValue)
        {
            return null;
        }

        return value.Value.Kind switch
        {
            DateTimeKind.Utc => value.Value,
            DateTimeKind.Local => value.Value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)
        };
    }

    private static string? CanonicalizeUrl(string? value)
    {
        var trimmed = NormalizeOptional(value);
        if (trimmed is null)
        {
            return null;
        }

        if (Uri.TryCreate(trimmed, UriKind.Absolute, out _))
        {
            return trimmed;
        }

        var match = Regex.Match(trimmed, @"https?://[^\s,]+", RegexOptions.IgnoreCase);
        return match.Success ? match.Value.Trim() : trimmed;
    }

    private static string? BuildInferredRangeSummary(JsonElement? estimatedRange)
    {
        if (estimatedRange is null || estimatedRange.Value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return null;
        }

        return estimatedRange.Value.ValueKind switch
        {
            JsonValueKind.Array => string.Join(", ", estimatedRange.Value.EnumerateArray().Select(item => item.ToString())),
            _ => estimatedRange.Value.ToString()
        };
    }

    private sealed class PricingAnalysisSeedModel
    {
        public string? Name { get; set; }
        public string? Slug { get; set; }
        public string Industry { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? PromptTemplateKey { get; set; }
        public string? PromptVariablesJson { get; set; }
        [JsonPropertyName("extraction_date")]
        public DateTime? ExtractionDateUtc { get; set; }
        [JsonPropertyName("extraction_notes")]
        public JsonElement? ExtractionNotes { get; set; }
        public List<PricingCompetitorSeedModel> Competitors { get; set; } = new();
        [JsonPropertyName("companies")]
        public List<PricingCompetitorSeedModel> Companies { get; set; } = new();
    }

    private sealed class PricingCompetitorSeedModel
    {
        public string Name { get; set; } = string.Empty;
        public string? Website { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? Source { get; set; }
        [JsonPropertyName("pricing_visible")]
        public bool PricingVisible { get; set; }
        [JsonPropertyName("visibility_type")]
        public string? VisibilityType { get; set; }
        [JsonPropertyName("pricing_model")]
        public string? PricingModel { get; set; }
        [JsonPropertyName("price_min")]
        public decimal? PriceMin { get; set; }
        [JsonPropertyName("price_max")]
        public decimal? PriceMax { get; set; }
        [JsonPropertyName("source_type")]
        public string? SourceType { get; set; }
        public string? Confidence { get; set; }
        public PricingInferredSeedModel? Inferred { get; set; }
        public string? Notes { get; set; }
        [JsonPropertyName("pricing_gaps")]
        public string? PricingGaps { get; set; }
        public string? Caution { get; set; }
        [JsonPropertyName("third_party_fallback")]
        public PricingThirdPartyFallbackSeedModel? ThirdPartyFallback { get; set; }
        public int? SortOrder { get; set; }
        public List<PricingEntrySeedModel> Pricing { get; set; } = new();
    }

    private sealed class PricingEntrySeedModel
    {
        public string Service { get; set; } = string.Empty;
        [JsonPropertyName("tier")]
        public string? Tier { get; set; }
        public decimal? Price { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string? Note { get; set; }
        public string? Billing { get; set; }
        public bool? IsStartingPrice { get; set; }
        public string? Source { get; set; }
        [JsonPropertyName("source_type")]
        public string? SourceType { get; set; }
        [JsonPropertyName("visibility_type")]
        public string? VisibilityType { get; set; }
        public bool? Inferred { get; set; }
    }

    private sealed class PricingInferredSeedModel
    {
        public string? Tier { get; set; }
        [JsonPropertyName("estimated_range")]
        public JsonElement? EstimatedRange { get; set; }
    }

    private sealed class PricingThirdPartyFallbackSeedModel
    {
        public string Source { get; set; } = string.Empty;
        [JsonPropertyName("hourly_rate_range")]
        public string? HourlyRateRange { get; set; }
        [JsonPropertyName("min_project_size")]
        public string? MinProjectSize { get; set; }
        public string? Confidence { get; set; }
    }
}
