using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scraper.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Sources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    BaseUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    SourceType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExtractionProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceId = table.Column<Guid>(type: "uuid", nullable: false),
                    Mode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    SchemaType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    SchemaDefinitionJson = table.Column<string>(type: "text", nullable: false),
                    ExampleInput = table.Column<string>(type: "text", nullable: true),
                    ExampleOutput = table.Column<string>(type: "text", nullable: true),
                    PromptInstructions = table.Column<string>(type: "text", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtractionProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExtractionProfiles_Sources_SourceId",
                        column: x => x.SourceId,
                        principalTable: "Sources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ScrapeJobs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    AttemptCount = table.Column<int>(type: "integer", nullable: false),
                    TriggeredBy = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    StartedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FinishedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ErrorMessage = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScrapeJobs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScrapeJobs_Sources_SourceId",
                        column: x => x.SourceId,
                        principalTable: "Sources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ScrapeResults",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JobId = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExternalId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    LocationName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Street = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    City = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Region = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    PostalCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Country = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Phone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    HoursJson = table.Column<string>(type: "text", nullable: true),
                    Latitude = table.Column<double>(type: "double precision", nullable: true),
                    Longitude = table.Column<double>(type: "double precision", nullable: true),
                    RawJson = table.Column<string>(type: "text", nullable: true),
                    Hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScrapeResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScrapeResults_ScrapeJobs_JobId",
                        column: x => x.JobId,
                        principalTable: "ScrapeJobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScrapeResults_Sources_SourceId",
                        column: x => x.SourceId,
                        principalTable: "Sources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Sources",
                columns: new[] { "Id", "BaseUrl", "CreatedAtUtc", "IsActive", "Name", "SourceType" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), "https://example.com/stores", new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), true, "Demo Store Locator", "StaticHtml" });

            migrationBuilder.InsertData(
                table: "ExtractionProfiles",
                columns: new[] { "Id", "CreatedAtUtc", "ExampleInput", "ExampleOutput", "Mode", "PromptInstructions", "SchemaDefinitionJson", "SchemaType", "SourceId" },
                values: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), "<html><body><div class='store'>Demo Store</div></body></html>", "[\n  {\n    \"name\": \"Demo Store\",\n    \"street\": \"123 Example St\",\n    \"city\": \"Vancouver\",\n    \"region\": \"BC\",\n    \"postal_code\": \"V6B 1A1\",\n    \"country\": \"Canada\",\n    \"phone\": \"+1-555-0100\",\n    \"hours\": \"Mon-Fri 9:00-17:00\",\n    \"latitude\": 49.2827,\n    \"longitude\": -123.1207\n  }\n]", "Ai", "Extract normalized location records from store locator pages and return strict JSON that matches the schema.", "{\n  \"type\": \"object\",\n  \"name\": \"Location\",\n  \"properties\": {\n    \"name\": { \"type\": \"string\" },\n    \"street\": { \"type\": \"string\" },\n    \"city\": { \"type\": \"string\" },\n    \"region\": { \"type\": \"string\" },\n    \"postal_code\": { \"type\": \"string\" },\n    \"country\": { \"type\": \"string\" },\n    \"phone\": { \"type\": \"string\" },\n    \"hours\": { \"type\": \"string\" },\n    \"latitude\": { \"type\": \"number\" },\n    \"longitude\": { \"type\": \"number\" }\n  }\n}", "Location", new Guid("11111111-1111-1111-1111-111111111111") });

            migrationBuilder.CreateIndex(
                name: "IX_ExtractionProfiles_SourceId",
                table: "ExtractionProfiles",
                column: "SourceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScrapeJobs_SourceId",
                table: "ScrapeJobs",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_ScrapeJobs_Status",
                table: "ScrapeJobs",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ScrapeResults_JobId",
                table: "ScrapeResults",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_ScrapeResults_SourceId_CreatedAtUtc",
                table: "ScrapeResults",
                columns: new[] { "SourceId", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_ScrapeResults_SourceId_Hash",
                table: "ScrapeResults",
                columns: new[] { "SourceId", "Hash" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExtractionProfiles");

            migrationBuilder.DropTable(
                name: "ScrapeResults");

            migrationBuilder.DropTable(
                name: "ScrapeJobs");

            migrationBuilder.DropTable(
                name: "Sources");
        }
    }
}
