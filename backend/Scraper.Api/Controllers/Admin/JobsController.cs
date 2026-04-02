using Microsoft.AspNetCore.Mvc;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;

namespace Scraper.Api.Controllers.Admin;

[ApiController]
[Produces("application/json")]
[Route("api/admin/jobs")]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<JobListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<JobListItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        var jobs = await _jobService.GetAllAsync(cancellationToken);
        return Ok(jobs);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(JobDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<JobDetailDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var job = await _jobService.GetByIdAsync(id, cancellationToken);

        if (job is null)
        {
            return NotFound();
        }

        return Ok(job);
    }

    [HttpPost]
    [ProducesResponseType(typeof(JobDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<JobDetailDto>> Create(
        [FromBody] CreateJobRequest request,
        CancellationToken cancellationToken)
    {
        var job = await _jobService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = job.Id }, job);
    }

    [HttpPost("{id:guid}/retry")]
    [ProducesResponseType(typeof(RetryJobResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RetryJobResponseDto>> Retry(Guid id, CancellationToken cancellationToken)
    {
        var result = await _jobService.RetryAsync(id, cancellationToken);

        if (result is null)
        {
            return NotFound();
        }

        return CreatedAtAction(nameof(GetById), new { id = result.RetryJobId }, result);
    }
}
