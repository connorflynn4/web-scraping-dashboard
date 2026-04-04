using Microsoft.AspNetCore.Mvc;
using ClosedXML.Excel;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;

namespace Scraper.Api.Controllers.Admin;

[ApiController]
[Produces("application/json")]
[Route("api/admin/pricing-analyses")]
public class PricingAnalysesController : ControllerBase
{
    private readonly IPricingAnalysisService _pricingAnalysisService;

    public PricingAnalysesController(IPricingAnalysisService pricingAnalysisService)
    {
        _pricingAnalysisService = pricingAnalysisService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PricingAnalysisListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PricingAnalysisListItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        var analyses = await _pricingAnalysisService.GetAllAsync(cancellationToken);
        return Ok(analyses);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PricingAnalysisDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PricingAnalysisDetailDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var analysis = await _pricingAnalysisService.GetByIdAsync(id, cancellationToken);
        if (analysis is null)
        {
            return NotFound();
        }

        return Ok(analysis);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PricingAnalysisDetailDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<PricingAnalysisDetailDto>> Create(
        [FromBody] CreatePricingAnalysisRequest request,
        CancellationToken cancellationToken)
    {
        var analysis = await _pricingAnalysisService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = analysis.Id }, analysis);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(PricingAnalysisDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PricingAnalysisDetailDto>> Update(
        Guid id,
        [FromBody] UpdatePricingAnalysisRequest request,
        CancellationToken cancellationToken)
    {
        var analysis = await _pricingAnalysisService.UpdateAsync(id, request, cancellationToken);
        if (analysis is null)
        {
            return NotFound();
        }

        return Ok(analysis);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _pricingAnalysisService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost("{id:guid}/competitors")]
    [ProducesResponseType(typeof(PricingCompetitorDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PricingCompetitorDto>> CreateCompetitor(
        Guid id,
        [FromBody] CreatePricingCompetitorRequest request,
        CancellationToken cancellationToken)
    {
        var competitor = await _pricingAnalysisService.CreateCompetitorAsync(id, request, cancellationToken);
        if (competitor is null)
        {
            return NotFound();
        }

        return CreatedAtAction(nameof(GetById), new { id }, competitor);
    }

    [HttpGet("{id:guid}/export")]
    [ProducesResponseType(typeof(IReadOnlyList<PricingExportCompetitorDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<PricingExportCompetitorDto>>> Export(
        Guid id,
        CancellationToken cancellationToken)
    {
        var export = await _pricingAnalysisService.ExportAsync(id, cancellationToken);
        if (export is null)
        {
            return NotFound();
        }

        return Ok(export);
    }

    [HttpGet("{id:guid}/export/excel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExportExcel(Guid id, CancellationToken cancellationToken)
    {
        var analysis = await _pricingAnalysisService.GetByIdAsync(id, cancellationToken);
        if (analysis is null)
        {
            return NotFound();
        }

        using var workbook = new XLWorkbook();
        var summarySheet = workbook.Worksheets.Add("Summary");
        summarySheet.Cell(1, 1).Value = "Analysis";
        summarySheet.Cell(1, 2).Value = analysis.Name;
        summarySheet.Cell(2, 1).Value = "Industry";
        summarySheet.Cell(2, 2).Value = analysis.Industry;
        summarySheet.Cell(3, 1).Value = "Location";
        summarySheet.Cell(3, 2).Value = analysis.Location;
        summarySheet.Cell(4, 1).Value = "Competitors";
        summarySheet.Cell(4, 2).Value = analysis.Stats.CompetitorCount;
        summarySheet.Cell(5, 1).Value = "Total Pricing Rows";
        summarySheet.Cell(5, 2).Value = analysis.Stats.EntryCount;
        summarySheet.Cell(6, 1).Value = "Comparable Project Rows";
        summarySheet.Cell(6, 2).Value = analysis.Stats.ProjectPriceCount;
        summarySheet.Cell(7, 1).Value = "Stats Currency";
        summarySheet.Cell(7, 2).Value = analysis.Stats.StatsCurrency ?? "n/a";
        summarySheet.Cell(8, 1).Value = "Project Price Min";
        summarySheet.Cell(8, 2).Value = analysis.Stats.MinProjectPrice;
        summarySheet.Cell(9, 1).Value = "Project Price Max";
        summarySheet.Cell(9, 2).Value = analysis.Stats.MaxProjectPrice;
        summarySheet.Cell(10, 1).Value = "Project Price Average";
        summarySheet.Cell(10, 2).Value = analysis.Stats.AverageProjectPrice;
        summarySheet.Range("A1:B10").Style.Font.Bold = false;
        summarySheet.Range("A1:A10").Style.Font.Bold = true;
        summarySheet.Columns().AdjustToContents();

        var competitorSheet = workbook.Worksheets.Add("Competitors");
        competitorSheet.Cell(1, 1).Value = "Company";
        competitorSheet.Cell(1, 2).Value = "Location";
        competitorSheet.Cell(1, 3).Value = "Services Offered";
        competitorSheet.Cell(1, 4).Value = "Project Price Min";
        competitorSheet.Cell(1, 5).Value = "Project Price Max";
        competitorSheet.Cell(1, 6).Value = "Source";
        competitorSheet.Cell(1, 7).Value = "Notes";
        competitorSheet.Row(1).Style.Font.Bold = true;

        var competitorRowIndex = 2;
        foreach (var competitor in analysis.Competitors.OrderBy(competitor => competitor.SortOrder).ThenBy(competitor => competitor.Name))
        {
            var projectEntries = competitor.Entries
                .Where(entry => entry.BillingModel == Scraper.Domain.Enums.PricingBillingModel.Project)
                .ToList();

            competitorSheet.Cell(competitorRowIndex, 1).Value = competitor.Name;
            competitorSheet.Cell(competitorRowIndex, 2).Value = competitor.Location;
            competitorSheet.Cell(competitorRowIndex, 3).Value = string.Join(", ", competitor.Entries.Select(entry => entry.Service));
            if (projectEntries.Count > 0)
            {
                competitorSheet.Cell(competitorRowIndex, 4).Value = projectEntries.Min(entry => entry.Price);
                competitorSheet.Cell(competitorRowIndex, 5).Value = projectEntries.Max(entry => entry.Price);
            }
            competitorSheet.Cell(competitorRowIndex, 6).Value = competitor.SourceUrl;
            competitorSheet.Cell(competitorRowIndex, 7).Value = competitor.Notes;
            competitorRowIndex++;
        }

        competitorSheet.Columns().AdjustToContents();

        var pricingSheet = workbook.Worksheets.Add("Pricing Details");
        pricingSheet.Cell(1, 1).Value = "Company";
        pricingSheet.Cell(1, 2).Value = "Location";
        pricingSheet.Cell(1, 3).Value = "Service";
        pricingSheet.Cell(1, 4).Value = "Price";
        pricingSheet.Cell(1, 5).Value = "Currency";
        pricingSheet.Cell(1, 6).Value = "Billing";
        pricingSheet.Cell(1, 7).Value = "Starting Price";
        pricingSheet.Cell(1, 8).Value = "Note";
        pricingSheet.Cell(1, 9).Value = "Source";
        pricingSheet.Row(1).Style.Font.Bold = true;

        var rowIndex = 2;
        foreach (var competitor in analysis.Competitors.OrderBy(competitor => competitor.SortOrder).ThenBy(competitor => competitor.Name))
        {
            foreach (var entry in competitor.Entries.OrderBy(entry => entry.Service))
            {
                pricingSheet.Cell(rowIndex, 1).Value = competitor.Name;
                pricingSheet.Cell(rowIndex, 2).Value = competitor.Location;
                pricingSheet.Cell(rowIndex, 3).Value = entry.Service;
                pricingSheet.Cell(rowIndex, 4).Value = entry.Price;
                pricingSheet.Cell(rowIndex, 5).Value = entry.Currency;
                pricingSheet.Cell(rowIndex, 6).Value = entry.BillingModel.ToString().ToLowerInvariant();
                pricingSheet.Cell(rowIndex, 7).Value = entry.IsStartingPrice ? "Yes" : "No";
                pricingSheet.Cell(rowIndex, 8).Value = entry.Note;
                pricingSheet.Cell(rowIndex, 9).Value = competitor.SourceUrl;
                rowIndex++;
            }
        }

        pricingSheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;

        var fileName = $"{analysis.Slug}.xlsx";
        return File(
            stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }
}
