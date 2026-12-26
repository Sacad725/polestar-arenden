using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Application.Cases;

public static class CaseMapper
{
    // Beslutet visas i listan först när det är klart, inte när det väntar på teamledaren (US-3.6).
    public static CaseListItemDto ToListItem(ClaimCase c) => new(
        c.Id,
        c.CaseNumber,
        c.Workshop?.Name ?? "",
        c.CarModel,
        c.ProposedType.ToString(),
        c.Status.ToString(),
        c.CarStaysAtWorkshop,
        c.AssignedTo?.Name,
        c.SubmittedAt,
        c.Status == CaseStatus.Decided ? c.Decision?.Outcome.ToString() : null);

    // showPendingDecision = false: verkstaden ser inte beslutet förrän teamledaren har godkänt det (US-3.6).
    public static CaseDto ToDto(ClaimCase c, bool showPendingDecision = true) => new(
        c.Id,
        c.CaseNumber,
        c.Workshop?.Name ?? "",
        c.CreatedBy?.Name ?? "",
        c.AssignedTo?.Name,
        c.Vin,
        c.CarModel,
        c.FirstRegistrationDate,
        c.MileageKm,
        c.FaultDescription,
        c.EstimatedCost,
        c.ProposedType.ToString(),
        c.CarStaysAtWorkshop,
        c.Status.ToString(),
        c.SubmittedAt,
        c.Decision == null || (!showPendingDecision && c.Status != CaseStatus.Decided) ? null : new DecisionDto(
            c.Decision.Outcome.ToString(),
            c.Decision.ApprovedAmount,
            c.Decision.Motivation,
            c.Decision.DecidedBy?.Name ?? "",
            c.Decision.DecidedAt,
            c.Decision.ApprovedByTeamLead?.Name,
            c.Decision.ApprovedByTeamLeadAt),
        c.Status == CaseStatus.WaitingForWorkshop
            ? c.Events.LastOrDefault(e => e.EventType == EventType.InfoRequested)?.Comment
            : null);

    // US-3.2 Historiken. Verkstaden ser vem som gjorde vad och när, men inte den interna texten:
    // teamledarens kommentar till handläggaren, och beslutstext som inte är det slutliga beslutet
    // (väntar på teamledaren eller skickades tillbaka). Handläggare och teamledare ser allt.
    public static List<CaseEventDto> ToEventDtos(ClaimCase c, bool forWorkshop)
    {
        var events = c.Events.OrderBy(e => e.CreatedAt).ThenBy(e => e.Id).ToList();
        var finalDecision = c.Status == CaseStatus.Decided
            ? events.LastOrDefault(e => e.EventType == EventType.Decided)
            : null;

        return events.Select(e =>
        {
            var dto = ToDto(e);
            var hide = forWorkshop && (e.EventType == EventType.TeamLeadReturned
                || (e.EventType == EventType.Decided && e != finalDecision));
            return hide ? dto with { Comment = null } : dto;
        }).ToList();
    }

    public static CaseEventDto ToDto(CaseEvent e) => new(
        e.CreatedAt,
        e.User?.Name ?? "",
        e.User?.Role.ToString() ?? "",
        e.EventType.ToString(),
        e.FromStatus?.ToString(),
        e.ToStatus.ToString(),
        e.Comment);
}
