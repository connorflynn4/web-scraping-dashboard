using Microsoft.EntityFrameworkCore;
using Scraper.Application.DTOs;
using Scraper.Application.Exceptions;
using Scraper.Application.Interfaces;
using Scraper.Application.Validation;
using Scraper.Domain.Entities;
using Scraper.Domain.Enums;
using Scraper.Infrastructure.Persistence;

namespace Scraper.Infrastructure.Services;

public class CompanyService : ICompanyService
{
    private const string DefaultSchemaDefinitionJson = "{\"type\":\"object\",\"name\":\"Location\",\"properties\":{\"name\":{\"type\":\"string\"},\"street\":{\"type\":\"string\"},\"city\":{\"type\":\"string\"},\"region\":{\"type\":\"string\"},\"postalCode\":{\"type\":\"string\"},\"country\":{\"type\":\"string\"}}}";

    private readonly AppDbContext _dbContext;

    public CompanyService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<CompanyListItemDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Companies
            .AsNoTracking()
            .OrderBy(company => company.Name)
            .Select(company => new CompanyListItemDto(
                company.Id,
                company.Name,
                company.Industry,
                company.Slug,
                company.Website,
                company.AdapterKey,
                company.IsActive,
                company.CreatedAtUtc,
                company.LastSyncedAtUtc,
                company.LastSyncJobId,
                company.Source.ScrapeJobs
                    .OrderByDescending(job => job.CreatedAtUtc)
                    .Select(job => (JobStatus?)job.Status)
                    .FirstOrDefault(),
                company.Locations.Count(location => location.IsActive)))
            .ToListAsync(cancellationToken);
    }

    public async Task<CompanyDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbContext.Companies
            .AsNoTracking()
            .Where(company => company.Id == id)
            .Select(company => new CompanyDetailDto(
                company.Id,
                company.SourceId,
                company.Name,
                company.Industry,
                company.Slug,
                company.Website,
                company.AdapterKey,
                company.IsActive,
                company.CreatedAtUtc,
                company.LastSyncedAtUtc,
                company.LastSyncJobId,
                company.Source.ScrapeJobs
                    .OrderByDescending(job => job.CreatedAtUtc)
                    .Select(job => (JobStatus?)job.Status)
                    .FirstOrDefault(),
                company.Locations.Count(location => location.IsActive)))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CompanyLocationListItemDto>> GetLocationsAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var companyExists = await _dbContext.Companies
            .AsNoTracking()
            .AnyAsync(company => company.Id == id, cancellationToken);

        if (!companyExists)
        {
            return Array.Empty<CompanyLocationListItemDto>();
        }

        return await _dbContext.CompanyLocations
            .AsNoTracking()
            .Where(location => location.CompanyId == id && location.IsActive)
            .OrderBy(location => location.LocationName)
            .ThenBy(location => location.City)
            .Select(location => new CompanyLocationListItemDto(
                location.Id,
                location.CompanyId,
                location.ExternalId,
                location.LocationName,
                location.Street,
                location.City,
                location.Region,
                location.PostalCode,
                location.Country,
                location.Phone,
                location.HoursJson,
                location.Latitude,
                location.Longitude,
                location.RawJson,
                location.IsActive,
                location.CreatedAtUtc,
                location.UpdatedAtUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task<CompanyDetailDto> CreateAsync(CreateCompanyRequest request, CancellationToken cancellationToken)
    {
        RequestValidator.ValidateAndThrow(request);

        var normalizedSlug = request.Slug.Trim().ToLowerInvariant();
        var normalizedAdapterKey = request.AdapterKey.Trim().ToLowerInvariant();

        await EnsureUniqueAsync(normalizedSlug, null, cancellationToken);

        var now = DateTime.UtcNow;
        var companyId = Guid.NewGuid();
        var sourceId = Guid.NewGuid();

        var source = new Source
        {
            Id = sourceId,
            Name = request.Name.Trim(),
            BaseUrl = request.Website.Trim(),
            SourceType = SourceType.JsRendered,
            IsActive = request.IsActive,
            IsSystemManaged = true,
            CreatedAtUtc = now,
            ExtractionProfile = new ExtractionProfile
            {
                Id = Guid.NewGuid(),
                SourceId = sourceId,
                Mode = ExtractionMode.Ai,
                SchemaType = SchemaType.Location,
                SchemaDefinitionJson = DefaultSchemaDefinitionJson,
                PromptInstructions = "Internal company sync source. Use the dedicated company adapter flow.",
                CreatedAtUtc = now
            }
        };

        var company = new Company
        {
            Id = companyId,
            SourceId = sourceId,
            Name = request.Name.Trim(),
            Industry = request.Industry.Trim(),
            Slug = normalizedSlug,
            Website = request.Website.Trim(),
            AdapterKey = normalizedAdapterKey,
            IsActive = request.IsActive,
            CreatedAtUtc = now,
            Source = source
        };

        _dbContext.Companies.Add(company);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdRequiredAsync(company.Id, cancellationToken);
    }

    public async Task<CompanyDetailDto?> UpdateAsync(
        Guid id,
        UpdateCompanyRequest request,
        CancellationToken cancellationToken)
    {
        RequestValidator.ValidateAndThrow(request);

        var company = await _dbContext.Companies
            .Include(existing => existing.Source)
            .SingleOrDefaultAsync(existing => existing.Id == id, cancellationToken);

        if (company is null)
        {
            return null;
        }

        var normalizedSlug = request.Slug.Trim().ToLowerInvariant();
        var normalizedAdapterKey = request.AdapterKey.Trim().ToLowerInvariant();

        await EnsureUniqueAsync(normalizedSlug, company.Id, cancellationToken);

        company.Name = request.Name.Trim();
        company.Industry = request.Industry.Trim();
        company.Slug = normalizedSlug;
        company.Website = request.Website.Trim();
        company.AdapterKey = normalizedAdapterKey;
        company.IsActive = request.IsActive;

        company.Source.Name = company.Name;
        company.Source.BaseUrl = company.Website;
        company.Source.IsActive = company.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<ToggleCompanyResponseDto?> ToggleAsync(Guid id, CancellationToken cancellationToken)
    {
        var company = await _dbContext.Companies
            .Include(existing => existing.Source)
            .SingleOrDefaultAsync(existing => existing.Id == id, cancellationToken);

        if (company is null)
        {
            return null;
        }

        company.IsActive = !company.IsActive;
        company.Source.IsActive = company.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new ToggleCompanyResponseDto(company.Id, company.IsActive);
    }

    public async Task<CompanySyncQueuedDto?> QueueSyncAsync(Guid id, CancellationToken cancellationToken)
    {
        var company = await _dbContext.Companies
            .AsNoTracking()
            .Where(existing => existing.Id == id)
            .Select(existing => new
            {
                existing.Id,
                existing.SourceId,
                existing.IsActive,
                SourceIsActive = existing.Source.IsActive
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (company is null)
        {
            return null;
        }

        if (!company.IsActive || !company.SourceIsActive)
        {
            throw new DomainRuleException("A company sync cannot be queued while the company is inactive.");
        }

        var job = new ScrapeJob
        {
            Id = Guid.NewGuid(),
            SourceId = company.SourceId,
            CreatedAtUtc = DateTime.UtcNow,
            Status = JobStatus.Pending,
            AttemptCount = 0,
            TriggeredBy = "admin",
            StartedAtUtc = null,
            FinishedAtUtc = null,
            ErrorMessage = null
        };

        _dbContext.ScrapeJobs.Add(job);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CompanySyncQueuedDto(company.Id, job.Id, job.Status, job.CreatedAtUtc);
    }

    private async Task EnsureUniqueAsync(
        string slug,
        Guid? currentCompanyId,
        CancellationToken cancellationToken)
    {
        var slugExists = await _dbContext.Companies.AnyAsync(
            company => company.Slug == slug && company.Id != currentCompanyId,
            cancellationToken);

        if (slugExists)
        {
            throw new DomainRuleException($"A company with slug '{slug}' already exists.");
        }
    }

    private async Task<CompanyDetailDto> GetByIdRequiredAsync(Guid id, CancellationToken cancellationToken)
    {
        return await GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException($"Company '{id}' was not found after persistence.");
    }
}
