using Microsoft.AspNetCore.Mvc;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;

namespace Scraper.Api.Controllers.Admin;

[ApiController]
[Produces("application/json")]
[Route("api/admin/pricing-entries")]
public class PricingEntriesController : ControllerBase
{
    private readonly IPricingAnalysisService _pricingAnalysisService;

    public PricingEntriesController(IPricingAnalysisService pricingAnalysisService)
    {
        _pricingAnalysisService = pricingAnalysisService;
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(PricingEntryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PricingEntryDto>> Update(
        Guid id,
        [FromBody] UpdatePricingEntryRequest request,
        CancellationToken cancellationToken)
    {
        var entry = await _pricingAnalysisService.UpdateEntryAsync(id, request, cancellationToken);
        if (entry is null)
        {
            return NotFound();
        }

        return Ok(entry);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _pricingAnalysisService.DeleteEntryAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
