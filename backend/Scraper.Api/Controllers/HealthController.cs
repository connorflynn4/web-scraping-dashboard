using Microsoft.AspNetCore.Mvc;

namespace Scraper.Api.Controllers;

[ApiController]
[Produces("application/json")]
[Route("health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "Healthy",
            service = "Scraper.Api",
            utcTime = DateTime.UtcNow
        });
    }
}
