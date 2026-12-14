using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Application.Cases;

public static class CaseMapper
{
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
        c.SubmittedAt);
}
