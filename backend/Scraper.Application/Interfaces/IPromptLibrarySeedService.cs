namespace Scraper.Application.Interfaces;

public interface IPromptLibrarySeedService
{
    Task SeedAsync(CancellationToken cancellationToken);
}
