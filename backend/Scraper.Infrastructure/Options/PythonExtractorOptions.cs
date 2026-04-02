namespace Scraper.Infrastructure.Options;

public sealed class PythonExtractorOptions
{
    public const string SectionName = "PythonExtractor";

    public string BaseUrl { get; set; } = "http://localhost:8000";

    public int TimeoutSeconds { get; set; } = 30;

    public bool EnableMockFallback { get; set; } = true;
}
