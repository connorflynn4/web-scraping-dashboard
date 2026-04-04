using Microsoft.AspNetCore.Mvc;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;

namespace Scraper.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/prompt-library/templates")]
public class PromptLibraryController : ControllerBase
{
    private readonly IPromptLibraryService _promptLibraryService;

    public PromptLibraryController(IPromptLibraryService promptLibraryService)
    {
        _promptLibraryService = promptLibraryService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PromptLibraryTemplateListItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        var templates = await _promptLibraryService.GetAllAsync(cancellationToken);
        return Ok(templates);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PromptLibraryTemplateDetailDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var template = await _promptLibraryService.GetByIdAsync(id, cancellationToken);

        if (template is null)
        {
            return NotFound();
        }

        return Ok(template);
    }

    [HttpPost]
    public async Task<ActionResult<PromptLibraryTemplateDetailDto>> Create(
        [FromBody] CreatePromptLibraryTemplateRequest request,
        CancellationToken cancellationToken)
    {
        var template = await _promptLibraryService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = template.Id },
            template);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<PromptLibraryTemplateDetailDto>> Update(
        Guid id,
        [FromBody] UpdatePromptLibraryTemplateRequest request,
        CancellationToken cancellationToken)
    {
        var template = await _promptLibraryService.UpdateAsync(id, request, cancellationToken);

        if (template is null)
        {
            return NotFound();
        }

        return Ok(template);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _promptLibraryService.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
