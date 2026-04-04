namespace Scraper.Application.Interfaces;

public interface IPricingAnalysisSeedService
{
    Task SeedAsync(CancellationToken cancellationToken);
}
