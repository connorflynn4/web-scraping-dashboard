namespace Scraper.Infrastructure.Options;

public sealed class WorkerOptions
{
    public const string SectionName = "WorkerOptions";

    public int PollIntervalSeconds { get; set; } = 5;

    public int BatchSize { get; set; } = 3;

    public int StaleJobThresholdMinutes { get; set; } = 15;
}
