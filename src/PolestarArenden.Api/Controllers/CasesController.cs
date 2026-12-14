using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PolestarArenden.Application.Cases;

namespace PolestarArenden.Api.Controllers;

[ApiController]
[Route("api/cases")]
public class CasesController : ControllerBase
{
    private readonly CaseService _cases;

    public CasesController(CaseService cases)
    {
        _cases = cases;
    }

    // US-1.2 Lista ärenden. Verkstad får bara sina egna.
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] bool mine = false) =>
        Ok(await _cases.ListAsync(User.ToCurrentUser(), mine));

    // US-1.1 Skapa ärende. Bara verkstad, andra roller får 403.
    [HttpPost]
    [Authorize(Roles = "Workshop")]
    public async Task<IActionResult> Create(CreateCaseRequest request)
    {
        var created = await _cases.CreateAsync(User.ToCurrentUser(), request);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    // US-2.2 Ta ett ärende. Bara handläggare.
    [HttpPost("{id:int}/assign")]
    [Authorize(Roles = "Handler")]
    public async Task<IActionResult> Assign(int id) => Ok(await _cases.AssignAsync(User.ToCurrentUser(), id));
}
