using Microsoft.AspNetCore.Mvc;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;

namespace Scraper.Api.Controllers.Admin;

[ApiController]
[Produces("application/json")]
[Route("api/admin/results")]
public class ResultsController : ControllerBase
{
    private readonly IResultService _resultService;

    public ResultsController(IResultService resultService)
    {
        _resultService = resultService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ResultListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ResultListItemDto>>> GetAll(
        [FromQuery] Guid? sourceId,
        [FromQuery] Guid? companyId,
        CancellationToken cancellationToken)
    {
        var results = await _resultService.GetAllAsync(sourceId, companyId, cancellationToken);
        return Ok(results);
    }

    [HttpGet("~/api/admin/sources/{id:guid}/results")]
    [ProducesResponseType(typeof(SourceResultsResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SourceResultsResponseDto>> GetBySourceId(
        Guid id,
        CancellationToken cancellationToken)
    {
        var response = await _resultService.GetBySourceIdAsync(id, cancellationToken);

        if (response is null)
        {
            return NotFound();
        }

        return Ok(response);
    }
}
