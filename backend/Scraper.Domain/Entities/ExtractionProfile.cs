using Scraper.Domain.Enums;

namespace Scraper.Domain.Entities;

public class ExtractionProfile
{
    public Guid Id { get; set; }
    public Guid SourceId { get; set; }
    public ExtractionMode Mode { get; set; }
    public SchemaType SchemaType { get; set; }
    public string SchemaDefinitionJson { get; set; } = string.Empty;
    public string? ExampleInput { get; set; }
    public string? ExampleOutput { get; set; }
    public string? PromptInstructions { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public Source Source { get; set; } = null!;
}
