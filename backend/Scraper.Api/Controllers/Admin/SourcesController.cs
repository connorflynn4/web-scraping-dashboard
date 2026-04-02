using Microsoft.AspNetCore.Mvc;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;

namespace Scraper.Api.Controllers.Admin;

[ApiController]
[Produces("application/json")]
[Route("api/admin/sources")]
public class SourcesController : ControllerBase
{
    private readonly ISourceService _sourceService;

    public SourcesController(ISourceService sourceService)
    {
        _sourceService = sourceService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SourceListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SourceListItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        var sources = await _sourceService.GetAllAsync(cancellationToken);
        return Ok(sources);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(SourceDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SourceDetailDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var source = await _sourceService.GetByIdAsync(id, cancellationToken);

        if (source is null)
        {
            return NotFound();
        }

        return Ok(source);
    }

    [HttpPost]
    [ProducesResponseType(typeof(SourceDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SourceDetailDto>> Create(
        [FromBody] CreateSourceRequest request,
        CancellationToken cancellationToken)
    {
        var source = await _sourceService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = source.Id }, source);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(SourceDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SourceDetailDto>> Update(
        Guid id,
        [FromBody] UpdateSourceRequest request,
        CancellationToken cancellationToken)
    {
        var source = await _sourceService.UpdateAsync(id, request, cancellationToken);

        if (source is null)
        {
            return NotFound();
        }

        return Ok(source);
    }

    [HttpPatch("{id:guid}/toggle")]
    [ProducesResponseType(typeof(ToggleSourceResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ToggleSourceResponseDto>> Toggle(Guid id, CancellationToken cancellationToken)
    {
        var response = await _sourceService.ToggleAsync(id, cancellationToken);

        if (response is null)
        {
            return NotFound();
        }

        return Ok(response);
    }
}
