using Microsoft.AspNetCore.Mvc;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;

namespace Scraper.Api.Controllers.Admin;

[ApiController]
[Produces("application/json")]
[Route("api/admin/companies")]
public class CompaniesController : ControllerBase
{
    private readonly ICompanyService _companyService;

    public CompaniesController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CompanyListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CompanyListItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        var companies = await _companyService.GetAllAsync(cancellationToken);
        return Ok(companies);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CompanyDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CompanyDetailDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var company = await _companyService.GetByIdAsync(id, cancellationToken);

        if (company is null)
        {
            return NotFound();
        }

        return Ok(company);
    }

    [HttpGet("{id:guid}/locations")]
    [ProducesResponseType(typeof(IReadOnlyList<CompanyLocationListItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<CompanyLocationListItemDto>>> GetLocations(
        Guid id,
        CancellationToken cancellationToken)
    {
        var company = await _companyService.GetByIdAsync(id, cancellationToken);

        if (company is null)
        {
            return NotFound();
        }

        var locations = await _companyService.GetLocationsAsync(id, cancellationToken);
        return Ok(locations);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CompanyDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CompanyDetailDto>> Create(
        [FromBody] CreateCompanyRequest request,
        CancellationToken cancellationToken)
    {
        var company = await _companyService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = company.Id }, company);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(CompanyDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CompanyDetailDto>> Update(
        Guid id,
        [FromBody] UpdateCompanyRequest request,
        CancellationToken cancellationToken)
    {
        var company = await _companyService.UpdateAsync(id, request, cancellationToken);

        if (company is null)
        {
            return NotFound();
        }

        return Ok(company);
    }

    [HttpPatch("{id:guid}/toggle")]
    [ProducesResponseType(typeof(ToggleCompanyResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ToggleCompanyResponseDto>> Toggle(Guid id, CancellationToken cancellationToken)
    {
        var response = await _companyService.ToggleAsync(id, cancellationToken);

        if (response is null)
        {
            return NotFound();
        }

        return Ok(response);
    }

    [HttpPost("{id:guid}/sync")]
    [ProducesResponseType(typeof(CompanySyncQueuedDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CompanySyncQueuedDto>> QueueSync(Guid id, CancellationToken cancellationToken)
    {
        var response = await _companyService.QueueSyncAsync(id, cancellationToken);

        if (response is null)
        {
            return NotFound();
        }

        return CreatedAtAction(nameof(GetById), new { id = response.CompanyId }, response);
    }
}
