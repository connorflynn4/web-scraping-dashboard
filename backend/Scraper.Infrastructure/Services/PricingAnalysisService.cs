using System.Linq.Expressions;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Scraper.Application.DTOs;
using Scraper.Application.Exceptions;
using Scraper.Application.Interfaces;
using Scraper.Application.Validation;
using Scraper.Domain.Entities;
using Scraper.Domain.Enums;
using Scraper.Infrastructure.Persistence;

namespace Scraper.Infrastructure.Services;

public class PricingAnalysisService : IPricingAnalysisService
{
    private readonly AppDbContext _dbContext;

    public PricingAnalysisService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<PricingAnalysisListItemDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.PricingAnalyses
            .AsNoTracking()
            .OrderBy(analysis => analysis.Name)
            .Select(analysis => new PricingAnalysisListItemDto(
                analysis.Id,
                analysis.Name,
                analysis.Slug,
                analysis.Industry,
                analysis.Location,
                analysis.UpdatedAtUtc,
                analysis.Competitors.Count,
                analysis.Competitors.SelectMany(competitor => competitor.Entries).Count()))
            .ToListAsync(cancellationToken);
    }

    public async Task<PricingAnalysisDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var analysis = await _dbContext.PricingAnalyses
            .AsNoTracking()
            .Include(existing => existing.Competitors.OrderBy(competitor => competitor.SortOrder).ThenBy(competitor => competitor.Name))
            .ThenInclude(competitor => competitor.Entries)
            .SingleOrDefaultAsync(existing => existing.Id == id, cancellationToken);

        return analysis is null ? null : MapDetail(analysis);
    }

    public async Task<PricingAnalysisDetailDto> CreateAsync(
        CreatePricingAnalysisRequest request,
        CancellationToken cancellationToken)
    {
        RequestValidator.ValidateAndThrow(request);

        var normalizedSlug = NormalizeSlug(request.Slug);
        await EnsureUniqueSlugAsync(normalizedSlug, null, cancellationToken);

        var now = DateTime.UtcNow;
        var analysis = new PricingAnalysis
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Slug = normalizedSlug,
            Industry = request.Industry.Trim(),
            Location = request.Location.Trim(),
            Description = NormalizeOptional(request.Description),
            PromptTemplateKey = NormalizeOptional(request.PromptTemplateKey),
            PromptVariablesJson = NormalizeOptional(request.PromptVariablesJson),
            ExtractionDateUtc = request.ExtractionDateUtc,
            ExtractionNotesJson = NormalizeOptional(request.ExtractionNotesJson),
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        _dbContext.PricingAnalyses.Add(analysis);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdRequiredAsync(analysis.Id, cancellationToken);
    }

    public async Task<PricingAnalysisDetailDto?> UpdateAsync(
        Guid id,
        UpdatePricingAnalysisRequest request,
        CancellationToken cancellationToken)
    {
        RequestValidator.ValidateAndThrow(request);

        var analysis = await _dbContext.PricingAnalyses.SingleOrDefaultAsync(
            existing => existing.Id == id,
            cancellationToken);

        if (analysis is null)
        {
            return null;
        }

        var normalizedSlug = NormalizeSlug(request.Slug);
        await EnsureUniqueSlugAsync(normalizedSlug, id, cancellationToken);

        analysis.Name = request.Name.Trim();
        analysis.Slug = normalizedSlug;
        analysis.Industry = request.Industry.Trim();
        analysis.Location = request.Location.Trim();
        analysis.Description = NormalizeOptional(request.Description);
        analysis.PromptTemplateKey = NormalizeOptional(request.PromptTemplateKey);
        analysis.PromptVariablesJson = NormalizeOptional(request.PromptVariablesJson);
        analysis.ExtractionDateUtc = request.ExtractionDateUtc;
        analysis.ExtractionNotesJson = NormalizeOptional(request.ExtractionNotesJson);
        analysis.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var analysis = await _dbContext.PricingAnalyses.SingleOrDefaultAsync(existing => existing.Id == id, cancellationToken);
        if (analysis is null)
        {
            return false;
        }

        _dbContext.PricingAnalyses.Remove(analysis);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<PricingCompetitorDto?> CreateCompetitorAsync(
        Guid analysisId,
        CreatePricingCompetitorRequest request,
        CancellationToken cancellationToken)
    {
        RequestValidator.ValidateAndThrow(request);

        var analysis = await _dbContext.PricingAnalyses.SingleOrDefaultAsync(existing => existing.Id == analysisId, cancellationToken);
        if (analysis is null)
        {
            return null;
        }

        var competitor = new PricingCompetitor
        {
            Id = Guid.NewGuid(),
            PricingAnalysisId = analysisId,
            Name = request.Name.Trim(),
            Website = NormalizeOptional(request.Website) ?? request.SourceUrl.Trim(),
            Location = request.Location.Trim(),
            SourceUrl = request.SourceUrl.Trim(),
            PricingVisible = request.PricingVisible,
            VisibilityType = request.VisibilityType,
            PricingModel = request.PricingModel,
            PriceMin = request.PriceMin,
            PriceMax = request.PriceMax,
            SourceType = request.SourceType,
            Confidence = request.Confidence,
            InferredTier = request.InferredTier,
            InferredEstimatedRangeJson = NormalizeOptional(request.InferredEstimatedRangeJson),
            Notes = NormalizeOptional(request.Notes),
            SortOrder = request.SortOrder
        };

        _dbContext.PricingCompetitors.Add(competitor);
        analysis.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetCompetitorAsync(competitor.Id, cancellationToken);
    }

    public async Task<PricingCompetitorDto?> UpdateCompetitorAsync(
        Guid competitorId,
        UpdatePricingCompetitorRequest request,
        CancellationToken cancellationToken)
    {
        RequestValidator.ValidateAndThrow(request);

        var competitor = await _dbContext.PricingCompetitors
            .Include(existing => existing.PricingAnalysis)
            .SingleOrDefaultAsync(existing => existing.Id == competitorId, cancellationToken);

        if (competitor is null)
        {
            return null;
        }

        competitor.Name = request.Name.Trim();
        competitor.Website = NormalizeOptional(request.Website) ?? request.SourceUrl.Trim();
        competitor.Location = request.Location.Trim();
        competitor.SourceUrl = request.SourceUrl.Trim();
        competitor.PricingVisible = request.PricingVisible;
        competitor.VisibilityType = request.VisibilityType;
        competitor.PricingModel = request.PricingModel;
        competitor.PriceMin = request.PriceMin;
        competitor.PriceMax = request.PriceMax;
        competitor.SourceType = request.SourceType;
        competitor.Confidence = request.Confidence;
        competitor.InferredTier = request.InferredTier;
        competitor.InferredEstimatedRangeJson = NormalizeOptional(request.InferredEstimatedRangeJson);
        competitor.Notes = NormalizeOptional(request.Notes);
        competitor.SortOrder = request.SortOrder;
        competitor.PricingAnalysis.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetCompetitorAsync(competitorId, cancellationToken);
    }

    public async Task<bool> DeleteCompetitorAsync(Guid competitorId, CancellationToken cancellationToken)
    {
        var competitor = await _dbContext.PricingCompetitors
            .Include(existing => existing.PricingAnalysis)
            .SingleOrDefaultAsync(existing => existing.Id == competitorId, cancellationToken);

        if (competitor is null)
        {
            return false;
        }

        competitor.PricingAnalysis.UpdatedAtUtc = DateTime.UtcNow;
        _dbContext.PricingCompetitors.Remove(competitor);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<PricingEntryDto?> CreateEntryAsync(
        Guid competitorId,
        CreatePricingEntryRequest request,
        CancellationToken cancellationToken)
    {
        RequestValidator.ValidateAndThrow(request);

        var competitor = await _dbContext.PricingCompetitors
            .Include(existing => existing.PricingAnalysis)
            .SingleOrDefaultAsync(existing => existing.Id == competitorId, cancellationToken);

        if (competitor is null)
        {
            return null;
        }

        var entry = new PricingEntry
        {
            Id = Guid.NewGuid(),
            PricingCompetitorId = competitorId,
            Service = request.Service.Trim(),
            Price = request.Price,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            BillingModel = request.BillingModel,
            IsStartingPrice = request.IsStartingPrice,
            SourceUrl = NormalizeOptional(request.SourceUrl),
            SourceType = request.SourceType,
            VisibilityType = request.VisibilityType,
            IsInferred = request.IsInferred,
            Note = NormalizeOptional(request.Note)
        };

        _dbContext.PricingEntries.Add(entry);
        competitor.PricingAnalysis.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetEntryAsync(entry.Id, cancellationToken);
    }

    public async Task<PricingEntryDto?> UpdateEntryAsync(
        Guid entryId,
        UpdatePricingEntryRequest request,
        CancellationToken cancellationToken)
    {
        RequestValidator.ValidateAndThrow(request);

        var entry = await _dbContext.PricingEntries
            .Include(existing => existing.PricingCompetitor)
            .ThenInclude(competitor => competitor.PricingAnalysis)
            .SingleOrDefaultAsync(existing => existing.Id == entryId, cancellationToken);

        if (entry is null)
        {
            return null;
        }

        entry.Service = request.Service.Trim();
        entry.Price = request.Price;
        entry.Currency = request.Currency.Trim().ToUpperInvariant();
        entry.BillingModel = request.BillingModel;
        entry.IsStartingPrice = request.IsStartingPrice;
        entry.SourceUrl = NormalizeOptional(request.SourceUrl);
        entry.SourceType = request.SourceType;
        entry.VisibilityType = request.VisibilityType;
        entry.IsInferred = request.IsInferred;
        entry.Note = NormalizeOptional(request.Note);
        entry.PricingCompetitor.PricingAnalysis.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetEntryAsync(entryId, cancellationToken);
    }

    public async Task<bool> DeleteEntryAsync(Guid entryId, CancellationToken cancellationToken)
    {
        var entry = await _dbContext.PricingEntries
            .Include(existing => existing.PricingCompetitor)
            .ThenInclude(competitor => competitor.PricingAnalysis)
            .SingleOrDefaultAsync(existing => existing.Id == entryId, cancellationToken);

        if (entry is null)
        {
            return false;
        }

        entry.PricingCompetitor.PricingAnalysis.UpdatedAtUtc = DateTime.UtcNow;
        _dbContext.PricingEntries.Remove(entry);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<PricingExportCompetitorDto>?> ExportAsync(Guid analysisId, CancellationToken cancellationToken)
    {
        var analysis = await _dbContext.PricingAnalyses
            .AsNoTracking()
            .Include(existing => existing.Competitors.OrderBy(competitor => competitor.SortOrder).ThenBy(competitor => competitor.Name))
            .ThenInclude(competitor => competitor.Entries)
            .SingleOrDefaultAsync(existing => existing.Id == analysisId, cancellationToken);

        if (analysis is null)
        {
            return null;
        }

        return analysis.Competitors
            .Select(competitor => new PricingExportCompetitorDto(
                competitor.Name,
                competitor.Website,
                competitor.Location,
                competitor.PricingVisible,
                competitor.VisibilityType,
                competitor.PricingModel,
                competitor.PriceMin,
                competitor.PriceMax,
                competitor.SourceType,
                competitor.Confidence,
                BuildInferredValue(competitor.InferredTier, competitor.InferredEstimatedRangeJson),
                competitor.Entries
                    .OrderBy(entry => entry.Service)
                    .Select(entry => new PricingExportEntryDto(
                        entry.Service,
                        entry.Price,
                        entry.Currency,
                        entry.SourceUrl,
                        entry.SourceType,
                        entry.VisibilityType,
                        entry.IsInferred,
                        BuildExportNote(entry),
                        entry.BillingModel.ToString().ToLowerInvariant()))
                    .ToList(),
                competitor.SourceUrl))
            .ToList();
    }

    private async Task EnsureUniqueSlugAsync(string slug, Guid? currentAnalysisId, CancellationToken cancellationToken)
    {
        var exists = await _dbContext.PricingAnalyses.AnyAsync(
            analysis => analysis.Slug == slug && analysis.Id != currentAnalysisId,
            cancellationToken);

        if (exists)
        {
            throw new DomainRuleException($"A pricing analysis with slug '{slug}' already exists.");
        }
    }

    private async Task<PricingAnalysisDetailDto> GetByIdRequiredAsync(Guid id, CancellationToken cancellationToken)
    {
        return await GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException($"Pricing analysis '{id}' was not found after persistence.");
    }

    private async Task<PricingCompetitorDto?> GetCompetitorAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbContext.PricingCompetitors
            .AsNoTracking()
            .Where(existing => existing.Id == id)
            .Select(existing => new PricingCompetitorDto(
                existing.Id,
                existing.PricingAnalysisId,
                existing.Name,
                existing.Website,
                existing.Location,
                existing.SourceUrl,
                existing.PricingVisible,
                existing.VisibilityType,
                existing.PricingModel,
                existing.PriceMin,
                existing.PriceMax,
                existing.SourceType,
                existing.Confidence,
                BuildInferredValue(existing.InferredTier, existing.InferredEstimatedRangeJson),
                existing.Notes,
                existing.SortOrder,
                existing.Entries
                    .OrderBy(entry => entry.Service)
                    .Select(MapEntryValue)
                    .ToList()))
            .SingleOrDefaultAsync(cancellationToken);
    }

    private async Task<PricingEntryDto?> GetEntryAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbContext.PricingEntries
            .AsNoTracking()
            .Where(existing => existing.Id == id)
            .Select(MapEntry)
            .SingleOrDefaultAsync(cancellationToken);
    }

    private static PricingAnalysisDetailDto MapDetail(PricingAnalysis analysis)
    {
        var competitors = analysis.Competitors
            .OrderBy(competitor => competitor.SortOrder)
            .ThenBy(competitor => competitor.Name)
            .Select(competitor => new PricingCompetitorDto(
                competitor.Id,
                competitor.PricingAnalysisId,
                competitor.Name,
                competitor.Website,
                competitor.Location,
                competitor.SourceUrl,
                competitor.PricingVisible,
                competitor.VisibilityType,
                competitor.PricingModel,
                competitor.PriceMin,
                competitor.PriceMax,
                competitor.SourceType,
                competitor.Confidence,
                BuildInferredValue(competitor.InferredTier, competitor.InferredEstimatedRangeJson),
                competitor.Notes,
                competitor.SortOrder,
                competitor.Entries
                    .OrderBy(entry => entry.Service)
                    .Select(MapEntryValue)
                    .ToList()))
            .ToList();

        var stats = BuildStats(analysis.Competitors.ToList());

        return new PricingAnalysisDetailDto(
            analysis.Id,
            analysis.Name,
            analysis.Slug,
            analysis.Industry,
            analysis.Location,
            analysis.Description,
            analysis.PromptTemplateKey,
            analysis.PromptVariablesJson,
            analysis.ExtractionDateUtc,
            analysis.ExtractionNotesJson,
            analysis.CreatedAtUtc,
            analysis.UpdatedAtUtc,
            stats,
            competitors);
    }

    private static PricingAnalysisStatsDto BuildStats(IReadOnlyCollection<PricingCompetitor> competitors)
    {
        var entries = competitors.SelectMany(competitor => competitor.Entries).ToList();
        var projectEntries = entries
            .Where(entry => entry.BillingModel == PricingBillingModel.Project && entry.Price.HasValue)
            .ToList();

        var statsCurrency = projectEntries
            .GroupBy(entry => entry.Currency.ToUpperInvariant())
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key)
            .Select(group => group.Key)
            .FirstOrDefault();

        var comparableProjectEntries = projectEntries
            .Where(entry => statsCurrency is null || entry.Currency.Equals(statsCurrency, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return new PricingAnalysisStatsDto(
            competitors.Count,
            entries.Count,
            comparableProjectEntries.Count,
            comparableProjectEntries.Count > 0 ? comparableProjectEntries.Min(entry => entry.Price!.Value) : null,
            comparableProjectEntries.Count > 0 ? comparableProjectEntries.Max(entry => entry.Price!.Value) : null,
            comparableProjectEntries.Count > 0 ? decimal.Round(comparableProjectEntries.Average(entry => entry.Price!.Value), 2) : null,
            statsCurrency);
    }

    private static Expression<Func<PricingEntry, PricingEntryDto>> MapEntry =>
        entry => new PricingEntryDto(
            entry.Id,
            entry.PricingCompetitorId,
            entry.Service,
            entry.Price,
            entry.Currency,
            entry.BillingModel,
            entry.IsStartingPrice,
            entry.SourceUrl,
            entry.SourceType,
            entry.VisibilityType,
            entry.IsInferred,
            entry.Note);

    private static PricingEntryDto MapEntryValue(PricingEntry entry) =>
        new(
            entry.Id,
            entry.PricingCompetitorId,
            entry.Service,
            entry.Price,
            entry.Currency,
            entry.BillingModel,
            entry.IsStartingPrice,
            entry.SourceUrl,
            entry.SourceType,
            entry.VisibilityType,
            entry.IsInferred,
            entry.Note);

    private static string NormalizeSlug(string value) => value.Trim().ToLowerInvariant();

    private static string? NormalizeOptional(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrWhiteSpace(trimmed) ? null : trimmed;
    }

    private static string? BuildExportNote(PricingEntry entry)
    {
        var notes = new List<string>();

        if (!string.IsNullOrWhiteSpace(entry.Note))
        {
            notes.Add(entry.Note.Trim());
        }

        if (entry.IsStartingPrice && !notes.Any(note => note.Contains("starting", StringComparison.OrdinalIgnoreCase)))
        {
            notes.Add("starting price");
        }

        return notes.Count > 0 ? string.Join("; ", notes) : null;
    }

    private static PricingInferredDto BuildInferredValue(PricingInferredTier? tier, string? estimatedRangeJson)
    {
        var estimatedRange = new List<decimal>();

        if (!string.IsNullOrWhiteSpace(estimatedRangeJson))
        {
            try
            {
                estimatedRange = JsonSerializer.Deserialize<List<decimal>>(estimatedRangeJson) ?? new List<decimal>();
            }
            catch (JsonException)
            {
                estimatedRange = new List<decimal>();
            }
        }

        return new PricingInferredDto(tier, estimatedRange);
    }
}
