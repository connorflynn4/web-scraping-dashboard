using Microsoft.EntityFrameworkCore;
using Scraper.Application.DTOs;
using Scraper.Application.Exceptions;
using Scraper.Application.Interfaces;
using Scraper.Application.Validation;
using Scraper.Domain.Entities;
using Scraper.Infrastructure.Persistence;

namespace Scraper.Infrastructure.Services;

public class PromptLibraryService : IPromptLibraryService
{
    private readonly AppDbContext _dbContext;

    public PromptLibraryService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<PromptLibraryTemplateListItemDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.PromptLibraryTemplates
            .AsNoTracking()
            .OrderBy(template => template.Category)
            .ThenBy(template => template.Name)
            .Select(template => new PromptLibraryTemplateListItemDto(
                template.Id,
                template.Key,
                template.Name,
                template.Category,
                template.Description,
                template.IsSystem,
                template.UpdatedAtUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task<PromptLibraryTemplateDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbContext.PromptLibraryTemplates
            .AsNoTracking()
            .Where(template => template.Id == id)
            .Select(MapDetail)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<PromptLibraryTemplateDetailDto> CreateAsync(
        CreatePromptLibraryTemplateRequest request,
        CancellationToken cancellationToken)
    {
        RequestValidator.ValidateAndThrow(request);

        var normalizedKey = NormalizeKey(request.Key);
        await EnsureUniqueKeyAsync(normalizedKey, null, cancellationToken);

        var now = DateTime.UtcNow;
        var template = new PromptLibraryTemplate
        {
            Id = Guid.NewGuid(),
            Key = normalizedKey,
            Name = request.Name.Trim(),
            Category = request.Category.Trim(),
            Description = NormalizeOptional(request.Description),
            TemplateBody = request.TemplateBody.Trim(),
            VariablesJson = request.VariablesJson.Trim(),
            IsSystem = false,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        _dbContext.PromptLibraryTemplates.Add(template);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdRequiredAsync(template.Id, cancellationToken);
    }

    public async Task<PromptLibraryTemplateDetailDto?> UpdateAsync(
        Guid id,
        UpdatePromptLibraryTemplateRequest request,
        CancellationToken cancellationToken)
    {
        RequestValidator.ValidateAndThrow(request);

        var template = await _dbContext.PromptLibraryTemplates.SingleOrDefaultAsync(existing => existing.Id == id, cancellationToken);

        if (template is null)
        {
            return null;
        }

        var normalizedKey = NormalizeKey(request.Key);
        await EnsureUniqueKeyAsync(normalizedKey, id, cancellationToken);

        template.Key = normalizedKey;
        template.Name = request.Name.Trim();
        template.Category = request.Category.Trim();
        template.Description = NormalizeOptional(request.Description);
        template.TemplateBody = request.TemplateBody.Trim();
        template.VariablesJson = request.VariablesJson.Trim();
        template.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var template = await _dbContext.PromptLibraryTemplates.SingleOrDefaultAsync(existing => existing.Id == id, cancellationToken);

        if (template is null)
        {
            return false;
        }

        _dbContext.PromptLibraryTemplates.Remove(template);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task EnsureUniqueKeyAsync(string key, Guid? currentId, CancellationToken cancellationToken)
    {
        var exists = await _dbContext.PromptLibraryTemplates.AnyAsync(
            template => template.Key == key && template.Id != currentId,
            cancellationToken);

        if (exists)
        {
            throw new DomainRuleException($"A prompt template with key '{key}' already exists.");
        }
    }

    private async Task<PromptLibraryTemplateDetailDto> GetByIdRequiredAsync(Guid id, CancellationToken cancellationToken)
    {
        return await GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException($"Prompt library template '{id}' was not found after persistence.");
    }

    private static string NormalizeKey(string value) => value.Trim().ToLowerInvariant();

    private static string? NormalizeOptional(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrWhiteSpace(trimmed) ? null : trimmed;
    }

    private static readonly System.Linq.Expressions.Expression<Func<PromptLibraryTemplate, PromptLibraryTemplateDetailDto>> MapDetail =
        template => new PromptLibraryTemplateDetailDto(
            template.Id,
            template.Key,
            template.Name,
            template.Category,
            template.Description,
            template.TemplateBody,
            template.VariablesJson,
            template.IsSystem,
            template.CreatedAtUtc,
            template.UpdatedAtUtc);
}
