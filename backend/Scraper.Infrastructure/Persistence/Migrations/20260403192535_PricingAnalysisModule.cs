using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scraper.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PricingAnalysisModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PricingAnalyses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Slug = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Industry = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Location = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    PromptTemplateKey = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    PromptVariablesJson = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PricingAnalyses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PricingCompetitors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PricingAnalysisId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Location = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    SourceUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PricingCompetitors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PricingCompetitors_PricingAnalyses_PricingAnalysisId",
                        column: x => x.PricingAnalysisId,
                        principalTable: "PricingAnalyses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PricingEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PricingCompetitorId = table.Column<Guid>(type: "uuid", nullable: false),
                    Service = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    BillingModel = table.Column<int>(type: "integer", nullable: false),
                    IsStartingPrice = table.Column<bool>(type: "boolean", nullable: false),
                    Note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PricingEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PricingEntries_PricingCompetitors_PricingCompetitorId",
                        column: x => x.PricingCompetitorId,
                        principalTable: "PricingCompetitors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PricingAnalyses_Slug",
                table: "PricingAnalyses",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PricingCompetitors_PricingAnalysisId",
                table: "PricingCompetitors",
                column: "PricingAnalysisId");

            migrationBuilder.CreateIndex(
                name: "IX_PricingEntries_PricingCompetitorId",
                table: "PricingEntries",
                column: "PricingCompetitorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PricingEntries");

            migrationBuilder.DropTable(
                name: "PricingCompetitors");

            migrationBuilder.DropTable(
                name: "PricingAnalyses");
        }
    }
}
