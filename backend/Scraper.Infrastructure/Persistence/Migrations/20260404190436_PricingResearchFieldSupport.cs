using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scraper.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PricingResearchFieldSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "PricingEntries",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(12,2)",
                oldPrecision: 12,
                oldScale: 2);

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "PricingEntries",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsInferred",
                table: "PricingEntries",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SourceType",
                table: "PricingEntries",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "FirstParty");

            migrationBuilder.AddColumn<string>(
                name: "SourceUrl",
                table: "PricingEntries",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VisibilityType",
                table: "PricingEntries",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "PageVisible");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "PricingCompetitors",
                type: "character varying(4000)",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Confidence",
                table: "PricingCompetitors",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "Low");

            migrationBuilder.AddColumn<string>(
                name: "InferredEstimatedRangeJson",
                table: "PricingCompetitors",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InferredTier",
                table: "PricingCompetitors",
                type: "character varying(16)",
                maxLength: 16,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PriceMax",
                table: "PricingCompetitors",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PriceMin",
                table: "PricingCompetitors",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PricingModel",
                table: "PricingCompetitors",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "CustomQuote");

            migrationBuilder.AddColumn<bool>(
                name: "PricingVisible",
                table: "PricingCompetitors",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SourceType",
                table: "PricingCompetitors",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "InferredOnly");

            migrationBuilder.AddColumn<string>(
                name: "VisibilityType",
                table: "PricingCompetitors",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "NotFound");

            migrationBuilder.AddColumn<string>(
                name: "Website",
                table: "PricingCompetitors",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE "PricingEntries"
                SET "SourceType" = 'FirstParty',
                    "VisibilityType" = 'PageVisible'
                WHERE "SourceType" = 'FirstParty'
                  OR "VisibilityType" = 'PageVisible';
                """);

            migrationBuilder.Sql("""
                UPDATE "PricingCompetitors"
                SET "Website" = "SourceUrl"
                WHERE "Website" = '' AND "SourceUrl" <> '';
                """);

            migrationBuilder.Sql("""
                UPDATE "PricingCompetitors" competitor
                SET "PricingVisible" = CASE
                        WHEN EXISTS (
                            SELECT 1
                            FROM "PricingEntries" entry
                            WHERE entry."PricingCompetitorId" = competitor."Id"
                        )
                        THEN TRUE
                        ELSE FALSE
                    END,
                    "VisibilityType" = CASE
                        WHEN EXISTS (
                            SELECT 1
                            FROM "PricingEntries" entry
                            WHERE entry."PricingCompetitorId" = competitor."Id"
                        )
                        THEN 'PageVisible'
                        ELSE 'NotFound'
                    END,
                    "PricingModel" = CASE
                        WHEN EXISTS (
                            SELECT 1
                            FROM "PricingEntries" entry
                            WHERE entry."PricingCompetitorId" = competitor."Id"
                        )
                        THEN 'Fixed'
                        ELSE 'CustomQuote'
                    END,
                    "SourceType" = CASE
                        WHEN EXISTS (
                            SELECT 1
                            FROM "PricingEntries" entry
                            WHERE entry."PricingCompetitorId" = competitor."Id"
                        )
                        THEN 'FirstParty'
                        ELSE 'InferredOnly'
                    END,
                    "Confidence" = CASE
                        WHEN EXISTS (
                            SELECT 1
                            FROM "PricingEntries" entry
                            WHERE entry."PricingCompetitorId" = competitor."Id"
                        )
                        THEN 'High'
                        ELSE 'Low'
                    END;
                """);

            migrationBuilder.Sql("""
                UPDATE "PricingCompetitors" competitor
                SET "PriceMin" = stats."MinPrice",
                    "PriceMax" = stats."MaxPrice"
                FROM (
                    SELECT "PricingCompetitorId", MIN("Price") AS "MinPrice", MAX("Price") AS "MaxPrice"
                    FROM "PricingEntries"
                    WHERE "Price" IS NOT NULL
                    GROUP BY "PricingCompetitorId"
                ) stats
                WHERE stats."PricingCompetitorId" = competitor."Id";
                """);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExtractionDateUtc",
                table: "PricingAnalyses",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExtractionNotesJson",
                table: "PricingAnalyses",
                type: "jsonb",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsInferred",
                table: "PricingEntries");

            migrationBuilder.DropColumn(
                name: "SourceType",
                table: "PricingEntries");

            migrationBuilder.DropColumn(
                name: "SourceUrl",
                table: "PricingEntries");

            migrationBuilder.DropColumn(
                name: "VisibilityType",
                table: "PricingEntries");

            migrationBuilder.DropColumn(
                name: "Confidence",
                table: "PricingCompetitors");

            migrationBuilder.DropColumn(
                name: "InferredEstimatedRangeJson",
                table: "PricingCompetitors");

            migrationBuilder.DropColumn(
                name: "InferredTier",
                table: "PricingCompetitors");

            migrationBuilder.DropColumn(
                name: "PriceMax",
                table: "PricingCompetitors");

            migrationBuilder.DropColumn(
                name: "PriceMin",
                table: "PricingCompetitors");

            migrationBuilder.DropColumn(
                name: "PricingModel",
                table: "PricingCompetitors");

            migrationBuilder.DropColumn(
                name: "PricingVisible",
                table: "PricingCompetitors");

            migrationBuilder.DropColumn(
                name: "SourceType",
                table: "PricingCompetitors");

            migrationBuilder.DropColumn(
                name: "VisibilityType",
                table: "PricingCompetitors");

            migrationBuilder.DropColumn(
                name: "Website",
                table: "PricingCompetitors");

            migrationBuilder.DropColumn(
                name: "ExtractionDateUtc",
                table: "PricingAnalyses");

            migrationBuilder.DropColumn(
                name: "ExtractionNotesJson",
                table: "PricingAnalyses");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "PricingEntries",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric(12,2)",
                oldPrecision: 12,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "PricingEntries",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "PricingCompetitors",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(4000)",
                oldMaxLength: 4000,
                oldNullable: true);
        }
    }
}
