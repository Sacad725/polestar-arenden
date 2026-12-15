using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Application.Cases;

public static class CaseMapper
{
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
        c.Decision?.Outcome.ToString());

    public static CaseDto ToDto(ClaimCase c) => new(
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
        c.Decision == null ? null : new DecisionDto(
            c.Decision.Outcome.ToString(),
            c.Decision.ApprovedAmount,
            c.Decision.Motivation,
            c.Decision.DecidedBy?.Name ?? "",
            c.Decision.DecidedAt),
        c.Status == CaseStatus.WaitingForWorkshop
            ? c.Events.LastOrDefault(e => e.EventType == EventType.InfoRequested)?.Comment
            : null);

    public static CaseEventDto ToDto(CaseEvent e) => new(
        e.CreatedAt,
        e.User?.Name ?? "",
        e.User?.Role.ToString() ?? "",
        e.EventType.ToString(),
        e.FromStatus?.ToString(),
        e.ToStatus.ToString(),
        e.Comment);
}
