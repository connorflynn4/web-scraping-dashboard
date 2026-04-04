using Microsoft.AspNetCore.Mvc;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;

namespace Scraper.Api.Controllers.Admin;

[ApiController]
[Produces("application/json")]
[Route("api/admin/pricing-competitors")]
public class PricingCompetitorsController : ControllerBase
{
    private readonly IPricingAnalysisService _pricingAnalysisService;

    public PricingCompetitorsController(IPricingAnalysisService pricingAnalysisService)
    {
        _pricingAnalysisService = pricingAnalysisService;
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(PricingCompetitorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PricingCompetitorDto>> Update(
        Guid id,
        [FromBody] UpdatePricingCompetitorRequest request,
        CancellationToken cancellationToken)
    {
        var competitor = await _pricingAnalysisService.UpdateCompetitorAsync(id, request, cancellationToken);
        if (competitor is null)
        {
            return NotFound();
        }

        return Ok(competitor);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _pricingAnalysisService.DeleteCompetitorAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost("{id:guid}/entries")]
    [ProducesResponseType(typeof(PricingEntryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PricingEntryDto>> CreateEntry(
        Guid id,
        [FromBody] CreatePricingEntryRequest request,
        CancellationToken cancellationToken)
    {
        var entry = await _pricingAnalysisService.CreateEntryAsync(id, request, cancellationToken);
        if (entry is null)
        {
            return NotFound();
        }

        return CreatedAtAction(nameof(CreateEntry), new { id }, entry);
    }
}
