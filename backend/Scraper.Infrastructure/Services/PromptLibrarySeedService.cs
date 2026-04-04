using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scraper.Application.Interfaces;
using Scraper.Domain.Entities;
using Scraper.Infrastructure.Persistence;

namespace Scraper.Infrastructure.Services;

public class PromptLibrarySeedService : IPromptLibrarySeedService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly AppDbContext _dbContext;
    private readonly ILogger<PromptLibrarySeedService> _logger;

    public PromptLibrarySeedService(AppDbContext dbContext, ILogger<PromptLibrarySeedService> logger)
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

        var seedFilePath = Path.Combine(AppContext.BaseDirectory, "SeedData", "prompt-library.seed.json");

        if (!File.Exists(seedFilePath))
        {
            _logger.LogWarning("Prompt library seed file was not found at {SeedFilePath}", seedFilePath);
            return;
        }

        var json = await File.ReadAllTextAsync(seedFilePath, cancellationToken);
        var templates = JsonSerializer.Deserialize<List<PromptLibraryTemplateSeedModel>>(json, JsonOptions) ?? new List<PromptLibraryTemplateSeedModel>();

        if (templates.Count == 0)
        {
            return;
        }

        foreach (var templateSeed in templates)
        {
            var normalizedKey = templateSeed.Key.Trim().ToLowerInvariant();
            var now = DateTime.UtcNow;
            var existing = await _dbContext.PromptLibraryTemplates.SingleOrDefaultAsync(
                template => template.Key == normalizedKey,
                cancellationToken);

            if (existing is null)
            {
                _dbContext.PromptLibraryTemplates.Add(new PromptLibraryTemplate
                {
                    Id = Guid.NewGuid(),
                    Key = normalizedKey,
                    Name = templateSeed.Name.Trim(),
                    Category = templateSeed.Category.Trim(),
                    Description = NormalizeOptional(templateSeed.Description),
                    TemplateBody = templateSeed.TemplateBody.Trim(),
                    VariablesJson = templateSeed.VariablesJson.Trim(),
                    IsSystem = templateSeed.IsSystem,
                    CreatedAtUtc = now,
                    UpdatedAtUtc = now
                });

                continue;
            }

            if (!existing.IsSystem)
            {
                continue;
            }

            existing.Name = templateSeed.Name.Trim();
            existing.Category = templateSeed.Category.Trim();
            existing.Description = NormalizeOptional(templateSeed.Description);
            existing.TemplateBody = templateSeed.TemplateBody.Trim();
            existing.VariablesJson = templateSeed.VariablesJson.Trim();
            existing.IsSystem = templateSeed.IsSystem;
            existing.UpdatedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static string? NormalizeOptional(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrWhiteSpace(trimmed) ? null : trimmed;
    }

    private sealed class PromptLibraryTemplateSeedModel
    {
        public string Key { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string TemplateBody { get; set; } = string.Empty;
        public string VariablesJson { get; set; } = "[]";
        public bool IsSystem { get; set; }
    }
}
