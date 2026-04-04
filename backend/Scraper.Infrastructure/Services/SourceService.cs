using Microsoft.EntityFrameworkCore;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;
using Scraper.Application.Validation;
using Scraper.Domain.Entities;
using Scraper.Domain.Enums;
using Scraper.Infrastructure.Persistence;

namespace Scraper.Infrastructure.Services;

public class SourceService : ISourceService
{
    private readonly AppDbContext _dbContext;

    public SourceService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<SourceListItemDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Sources
            .AsNoTracking()
            .Where(source => !source.IsSystemManaged)
            .OrderByDescending(source => source.CreatedAtUtc)
            .Select(source => new SourceListItemDto(
                source.Id,
                source.Name,
                source.BaseUrl,
                source.SourceType,
                source.IsActive,
                source.CreatedAtUtc,
                source.ExtractionProfile != null ? (ExtractionMode?)source.ExtractionProfile.Mode : null,
                source.ScrapeJobs
                    .OrderByDescending(job => job.CreatedAtUtc)
                    .Select(job => (JobStatus?)job.Status)
                    .FirstOrDefault()))
            .ToListAsync(cancellationToken);
    }

    public async Task<SourceDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbContext.Sources
            .AsNoTracking()
            .Where(source => source.Id == id && !source.IsSystemManaged)
            .Select(source => new SourceDetailDto(
                source.Id,
                source.Name,
                source.BaseUrl,
                source.SourceType,
                source.IsActive,
                source.CreatedAtUtc,
                source.ScrapeJobs.Count(),
                source.ScrapeResults.Count(),
                source.ExtractionProfile == null
                    ? null
                    : new ExtractionProfileDto(
                        source.ExtractionProfile.Id,
                        source.ExtractionProfile.SourceId,
                        source.ExtractionProfile.Mode,
                        source.ExtractionProfile.SchemaType,
                        source.ExtractionProfile.SchemaDefinitionJson,
                        source.ExtractionProfile.ExampleInput,
                        source.ExtractionProfile.ExampleOutput,
                        source.ExtractionProfile.PromptInstructions,
                        source.ExtractionProfile.CreatedAtUtc)))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<SourceDetailDto> CreateAsync(CreateSourceRequest request, CancellationToken cancellationToken)
    {
        RequestValidator.ValidateAndThrow(request);

        var now = DateTime.UtcNow;
        var sourceId = Guid.NewGuid();

        var source = new Source
        {
            Id = sourceId,
            Name = request.Name.Trim(),
            BaseUrl = request.BaseUrl.Trim(),
            SourceType = request.SourceType,
            IsActive = request.IsActive,
            IsSystemManaged = false,
            CreatedAtUtc = now
        };

        source.ExtractionProfile = new ExtractionProfile
        {
            Id = Guid.NewGuid(),
            SourceId = sourceId,
            Mode = request.ExtractionMode,
            SchemaType = request.SchemaType,
            SchemaDefinitionJson = request.SchemaDefinitionJson,
            ExampleInput = request.ExampleInput,
            ExampleOutput = request.ExampleOutput,
            PromptInstructions = request.PromptInstructions,
            CreatedAtUtc = now
        };

        _dbContext.Sources.Add(source);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdRequiredAsync(source.Id, cancellationToken);
    }

    public async Task<SourceDetailDto?> UpdateAsync(Guid id, UpdateSourceRequest request, CancellationToken cancellationToken)
    {
        RequestValidator.ValidateAndThrow(request);

        var source = await _dbContext.Sources
            .Include(existing => existing.ExtractionProfile)
            .SingleOrDefaultAsync(existing => existing.Id == id && !existing.IsSystemManaged, cancellationToken);

        if (source is null)
        {
            return null;
        }

        source.Name = request.Name.Trim();
        source.BaseUrl = request.BaseUrl.Trim();
        source.SourceType = request.SourceType;
        source.IsActive = request.IsActive;

        if (source.ExtractionProfile is null)
        {
            source.ExtractionProfile = new ExtractionProfile
            {
                Id = Guid.NewGuid(),
                SourceId = source.Id,
                CreatedAtUtc = DateTime.UtcNow
            };
        }

        source.ExtractionProfile.Mode = request.ExtractionMode;
        source.ExtractionProfile.SchemaType = request.SchemaType;
        source.ExtractionProfile.SchemaDefinitionJson = request.SchemaDefinitionJson;
        source.ExtractionProfile.ExampleInput = request.ExampleInput;
        source.ExtractionProfile.ExampleOutput = request.ExampleOutput;
        source.ExtractionProfile.PromptInstructions = request.PromptInstructions;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<ToggleSourceResponseDto?> ToggleAsync(Guid id, CancellationToken cancellationToken)
    {
        var source = await _dbContext.Sources.SingleOrDefaultAsync(
            existing => existing.Id == id && !existing.IsSystemManaged,
            cancellationToken);

        if (source is null)
        {
            return null;
        }

        source.IsActive = !source.IsActive;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new ToggleSourceResponseDto(source.Id, source.IsActive);
    }

    private async Task<SourceDetailDto> GetByIdRequiredAsync(Guid id, CancellationToken cancellationToken)
    {
        return await GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException($"Source '{id}' was not found after persistence.");
    }
}
