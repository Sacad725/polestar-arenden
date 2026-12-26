using PolestarArenden.Application.Common;
using PolestarArenden.Domain.Entities;
using PolestarArenden.Domain.Exceptions;

namespace PolestarArenden.Application.Cases;

public class CaseService
{
    private readonly ICaseRepository _cases;
    private readonly IClock _clock;

    public CaseService(ICaseRepository cases, IClock clock)
    {
        _cases = cases;
        _clock = clock;
    }

    // US-1.1 Skapa ärende. Ärendet kopplas alltid till den inloggades verkstad.
    public async Task<CaseDto> CreateAsync(CurrentUser user, CreateCaseRequest request)
    {
        if (user.Role != Role.Workshop || user.WorkshopId == null)
        {
            throw new ForbiddenException("Bara verkstäder kan skapa ärenden");
        }

        var today = DateOnly.FromDateTime(_clock.UtcNow);
        if (request.FirstRegistrationDate > today)
        {
            throw new ValidationException(nameof(request.FirstRegistrationDate), "Första registrering kan inte vara i framtiden");
        }

        var claim = ClaimCase.Submit(user.Id, user.WorkshopId.Value, request.Vin!, request.CarModel!,
            request.FirstRegistrationDate!.Value, request.MileageKm!.Value, request.FaultDescription!,
            request.EstimatedCost!.Value, request.ProposedType!.Value, request.CarStaysAtWorkshop, _clock.UtcNow);

        await _cases.AddAsync(claim);
        await _cases.SaveChangesAsync();

        // Ärendenumret bygger på id, som vi får först när ärendet är sparat.
        claim.CaseNumber = $"A-{1000 + claim.Id}";
        await _cases.SaveChangesAsync();

        var saved = await _cases.GetByIdAsync(claim.Id);
        return CaseMapper.ToDto(saved!);
    }

    // US-1.2 och MB-1: verkstaden ser bara sin egen verkstads ärenden. Handläggare och teamledare ser alla.
    // onlyMine: bara ärenden där jag är ansvarig (för handläggaren).
    public async Task<List<CaseListItemDto>> ListAsync(CurrentUser user, bool onlyMine = false)
    {
        int? workshopId = user.Role == Role.Workshop ? user.WorkshopId ?? -1 : null;
        var cases = await _cases.ListAsync(workshopId);
        return cases
            .Where(c => !onlyMine || c.AssignedToId == user.Id)
            .OrderByDescending(c => c.SubmittedAt)
            .Select(CaseMapper.ToListItem)
            .ToList();
    }

    // US-2.1 Kön: bara inskickade ärenden som inte är tagna, i rätt ordning.
    public async Task<List<CaseListItemDto>> GetQueueAsync()
    {
        var cases = await _cases.ListUnassignedSubmittedAsync();
        return CaseQueue.Order(cases).Select(CaseMapper.ToListItem).ToList();
    }

    // US-2.2 Ta ett ärende.
    public async Task<CaseDto> AssignAsync(CurrentUser user, int caseId)
    {
        if (user.Role != Role.Handler)
        {
            throw new ForbiddenException();
        }

        var claim = await _cases.GetByIdAsync(caseId) ?? throw new NotFoundException();
        claim.Assign(user.Id, _clock.UtcNow);
        await _cases.SaveChangesAsync();

        var saved = await _cases.GetByIdAsync(caseId);
        return CaseMapper.ToDto(saved!);
    }

    // Ett ärende. MB-1: en verkstad som frågar efter en annan verkstads ärende får 404,
    // så att den inte ens får veta att ärendet finns.
    // US-3.6: verkstaden ser beslutet först när det är klart, inte medan det väntar på teamledaren.
    public async Task<CaseDto> GetAsync(CurrentUser user, int caseId) =>
        CaseMapper.ToDto(await GetVisibleAsync(user, caseId), showPendingDecision: user.Role != Role.Workshop);

    // US-2.3 Besluta med motivering.
    public async Task<CaseDto> DecideAsync(CurrentUser user, int caseId, DecideRequest request)
    {
        if (user.Role != Role.Handler)
        {
            throw new ForbiddenException();
        }

        var claim = await _cases.GetByIdAsync(caseId) ?? throw new NotFoundException();
        claim.Decide(user.Id, request.Outcome!.Value, request.ApprovedAmount, request.Motivation, _clock.UtcNow);
        await _cases.SaveChangesAsync();

        var saved = await _cases.GetByIdAsync(caseId);
        return CaseMapper.ToDto(saved!);
    }


    // US-3.6 Teamledaren godkänner eller skickar tillbaka ett beslut över 20 000 kr.
    public async Task<CaseDto> TeamLeadApprovalAsync(CurrentUser user, int caseId, TeamLeadApprovalRequest request)
    {
        if (user.Role != Role.TeamLead)
        {
            throw new ForbiddenException();
        }

        var claim = await _cases.GetByIdAsync(caseId) ?? throw new NotFoundException();
        if (request.Approve!.Value)
        {
            claim.ApproveByTeamLead(user.Id, _clock.UtcNow);
        }
        else
        {
            var removed = claim.ReturnByTeamLead(user.Id, request.Comment, _clock.UtcNow);
            _cases.RemoveDecision(removed);
        }
        await _cases.SaveChangesAsync();

        var saved = await _cases.GetByIdAsync(caseId);
        return CaseMapper.ToDto(saved!);
    }


    // US-2.4 Begära komplettering.
    public async Task<CaseDto> RequestInfoAsync(CurrentUser user, int caseId, RequestInfoRequest request)
    {
        if (user.Role != Role.Handler)
        {
            throw new ForbiddenException();
        }

        var claim = await _cases.GetByIdAsync(caseId) ?? throw new NotFoundException();
        claim.RequestInfo(user.Id, request.Comment, _clock.UtcNow);
        await _cases.SaveChangesAsync();

        var saved = await _cases.GetByIdAsync(caseId);
        return CaseMapper.ToDto(saved!);
    }


    // US-1.4 Komplettera ärende. Bara den egna verkstaden (andra får 404, MB-1).
    public async Task<CaseDto> ComplementAsync(CurrentUser user, int caseId, ComplementRequest request)
    {
        if (user.Role != Role.Workshop)
        {
            throw new ForbiddenException();
        }

        var claim = await GetVisibleAsync(user, caseId);
        claim.Complement(user.Id, request.FaultDescription!, request.EstimatedCost!.Value, request.MileageKm!.Value,
            request.Reply, _clock.UtcNow);
        await _cases.SaveChangesAsync();

        var saved = await _cases.GetByIdAsync(caseId);
        return CaseMapper.ToDto(saved!);
    }


    // US-3.2 Historik. Samma regel som för ärendet: andra verkstäder får 404 (MB-1).
    // Verkstaden ser inte den interna texten (Komplettering Del B, punkt 5).
    public async Task<List<CaseEventDto>> GetEventsAsync(CurrentUser user, int caseId)
    {
        var claim = await GetVisibleAsync(user, caseId);
        return CaseMapper.ToEventDtos(claim, forWorkshop: user.Role == Role.Workshop);
    }

    private async Task<ClaimCase> GetVisibleAsync(CurrentUser user, int caseId)
    {
        var claim = await _cases.GetByIdAsync(caseId);
        if (claim == null || (user.Role == Role.Workshop && claim.WorkshopId != user.WorkshopId))
        {
            throw new NotFoundException();
        }
        return claim;
    }
}
