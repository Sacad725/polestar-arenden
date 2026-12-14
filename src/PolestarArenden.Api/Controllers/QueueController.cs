using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PolestarArenden.Application.Cases;

namespace PolestarArenden.Api.Controllers;

// US-2.1 Kön. Bara handläggare, andra roller får 403.
[ApiController]
[Route("api/queue")]
[Authorize(Roles = "Handler")]
public class QueueController : ControllerBase
{
    private readonly CaseService _cases;

    public QueueController(CaseService cases)
    {
        _cases = cases;
    }

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _cases.GetQueueAsync());
}
