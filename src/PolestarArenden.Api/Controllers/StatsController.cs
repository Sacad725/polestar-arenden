using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PolestarArenden.Application.Stats;

namespace PolestarArenden.Api.Controllers;

// All statistik är bara för teamledaren. Verkstad och handläggare får 403 (MB-3).
[ApiController]
[Route("api/stats")]
[Authorize(Roles = "TeamLead")]
public class StatsController : ControllerBase
{
    private readonly StatsService _stats;

    public StatsController(StatsService stats)
    {
        _stats = stats;
    }

    // US-3.1 Beslutstid: genomsnitt, median och andel inom 2 arbetsdagar.
    [HttpGet("decision-time")]
    public async Task<IActionResult> DecisionTime() => Ok(await _stats.GetDecisionTimeAsync());

    // US-3.5 Beslutstid per handläggare. Handläggare får 403 (MB-5).
    [HttpGet("per-handler")]
    public async Task<IActionResult> PerHandler() => Ok(await _stats.GetPerHandlerAsync());
}
