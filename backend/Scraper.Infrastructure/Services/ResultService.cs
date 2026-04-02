using Microsoft.EntityFrameworkCore;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;
using Scraper.Infrastructure.Persistence;

namespace Scraper.Infrastructure.Services;

public class ResultService : IResultService
{
    private readonly AppDbContext _dbContext;

    public ResultService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<ResultListItemDto>> GetAllAsync(Guid? sourceId, CancellationToken cancellationToken)
    {
        var query = _dbContext.ScrapeResults
            .AsNoTracking()
            .AsQueryable();

        if (sourceId.HasValue)
        {
            query = query.Where(result => result.SourceId == sourceId.Value);
        }

        return await query
            .OrderByDescending(result => result.CreatedAtUtc)
            .Select(result => new ResultListItemDto(
                result.Id,
                result.JobId,
                result.SourceId,
                result.ExternalId,
                result.LocationName,
                result.Street,
                result.City,
                result.Region,
                result.PostalCode,
                result.Country,
                result.Phone,
                result.HoursJson,
                result.Latitude,
                result.Longitude,
                result.RawJson,
                result.Hash,
                result.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task<SourceResultsResponseDto?> GetBySourceIdAsync(Guid sourceId, CancellationToken cancellationToken)
    {
        var source = await _dbContext.Sources
            .AsNoTracking()
            .Where(existing => existing.Id == sourceId)
            .Select(existing => new { existing.Id, existing.Name })
            .SingleOrDefaultAsync(cancellationToken);

        if (source is null)
        {
            return null;
        }

        var results = await GetAllAsync(sourceId, cancellationToken);

        return new SourceResultsResponseDto(
            source.Id,
            source.Name,
            results.Count,
            results);
    }
}
