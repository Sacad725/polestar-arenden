using Microsoft.AspNetCore.Mvc;

namespace PolestarArenden.Api.Controllers;

// Enkel koll att API:t är igång. Används också av Render.
[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "ok" });
}
