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

    // Ett ärende. Verkstad får 404 för andra verkstäders ärenden (MB-1).
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id) => Ok(await _cases.GetAsync(User.ToCurrentUser(), id));

    // US-2.3 Besluta. Bara handläggare (MB-2: verkstad får 403).
    [HttpPost("{id:int}/decision")]
    [Authorize(Roles = "Handler")]
    public async Task<IActionResult> Decide(int id, DecideRequest request) =>
        Ok(await _cases.DecideAsync(User.ToCurrentUser(), id, request));

    // US-3.6 Godkänna eller skicka tillbaka ett beslut över 20 000 kr. Bara teamledare (handläggare får 403).
    [HttpPost("{id:int}/teamlead-approval")]
    [Authorize(Roles = "TeamLead")]
    public async Task<IActionResult> TeamLeadApproval(int id, TeamLeadApprovalRequest request) =>
        Ok(await _cases.TeamLeadApprovalAsync(User.ToCurrentUser(), id, request));

    // US-2.4 Begära komplettering. Bara handläggare.
    [HttpPost("{id:int}/request-info")]
    [Authorize(Roles = "Handler")]
    public async Task<IActionResult> RequestInfo(int id, RequestInfoRequest request) =>
        Ok(await _cases.RequestInfoAsync(User.ToCurrentUser(), id, request));

    // US-1.4 Komplettera. Bara verkstad, och bara egna ärenden (annars 404).
    [HttpPut("{id:int}/complement")]
    [Authorize(Roles = "Workshop")]
    public async Task<IActionResult> Complement(int id, ComplementRequest request) =>
        Ok(await _cases.ComplementAsync(User.ToCurrentUser(), id, request));

    // US-3.2 Historik. Det finns inga endpoints för att ändra eller ta bort händelser eller beslut (MB-6).
    [HttpGet("{id:int}/events")]
    public async Task<IActionResult> Events(int id) => Ok(await _cases.GetEventsAsync(User.ToCurrentUser(), id));
}
