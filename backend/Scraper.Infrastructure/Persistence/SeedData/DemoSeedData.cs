namespace Scraper.Infrastructure.Persistence.SeedData;

internal static class DemoSeedData
{
    public static readonly Guid SourceId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid ExtractionProfileId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly DateTime CreatedAtUtc = new(2026, 3, 31, 0, 0, 0, DateTimeKind.Utc);

    public const string SourceName = "Demo Store Locator";
    public const string BaseUrl = "https://example.com/stores";
    public const string SchemaDefinitionJson =
        """
        {
          "type": "object",
          "name": "Location",
          "properties": {
            "name": { "type": "string" },
            "street": { "type": "string" },
            "city": { "type": "string" },
            "region": { "type": "string" },
            "postal_code": { "type": "string" },
            "country": { "type": "string" },
            "phone": { "type": "string" },
            "hours": { "type": "string" },
            "latitude": { "type": "number" },
            "longitude": { "type": "number" }
          }
        }
        """;
    public const string ExampleInput = "<html><body><div class='store'>Demo Store</div></body></html>";
    public const string ExampleOutput =
        """
        [
          {
            "name": "Demo Store",
            "street": "123 Example St",
            "city": "Vancouver",
            "region": "BC",
            "postal_code": "V6B 1A1",
            "country": "Canada",
            "phone": "+1-555-0100",
            "hours": "Mon-Fri 9:00-17:00",
            "latitude": 49.2827,
            "longitude": -123.1207
          }
        ]
        """;
    public const string PromptInstructions =
        "Extract normalized location records from store locator pages and return strict JSON that matches the schema.";
}
