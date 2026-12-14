using PolestarArenden.Domain.Exceptions;

namespace PolestarArenden.Domain.Entities;

// Ett ärende om garanti eller goodwill från en verkstad.
public class ClaimCase
{
    public int Id { get; set; }
    public string CaseNumber { get; set; } = "";

    public int WorkshopId { get; set; }
    public Workshop? Workshop { get; set; }
    public int CreatedById { get; set; }
    public User? CreatedBy { get; set; }
    public int? AssignedToId { get; set; }
    public User? AssignedTo { get; set; }

    public string Vin { get; set; } = "";
    public string CarModel { get; set; } = "";
    public DateOnly FirstRegistrationDate { get; set; }
    public int MileageKm { get; set; }
    public string FaultDescription { get; set; } = "";
    public decimal EstimatedCost { get; set; }
    public ClaimType ProposedType { get; set; }
    public ClaimType? FinalType { get; set; }

    // US-1.3: bilen står kvar på verkstaden, ärendet ska tas först.
    public bool CarStaysAtWorkshop { get; set; }

    public CaseStatus Status { get; set; }
    public DateTime SubmittedAt { get; set; }

    public List<CaseEvent> Events { get; set; } = new();

    // Verkstaden skickar in ett nytt ärende (US-1.1).
    public static ClaimCase Submit(int userId, int workshopId, string vin, string carModel,
        DateOnly firstRegistrationDate, int mileageKm, string faultDescription,
        decimal estimatedCost, ClaimType proposedType, bool carStaysAtWorkshop, DateTime now)
    {
        var claim = new ClaimCase
        {
            WorkshopId = workshopId,
            CreatedById = userId,
            Vin = vin.Trim().ToUpperInvariant(),
            CarModel = carModel.Trim(),
            FirstRegistrationDate = firstRegistrationDate,
            MileageKm = mileageKm,
            FaultDescription = faultDescription.Trim(),
            EstimatedCost = estimatedCost,
            ProposedType = proposedType,
            CarStaysAtWorkshop = carStaysAtWorkshop,
            Status = CaseStatus.Submitted,
            SubmittedAt = now,
        };
        claim.AddEvent(userId, EventType.Created, CaseStatus.Submitted, null, now);
        return claim;
    }


    // US-2.2 Handläggaren tar ärendet och blir ansvarig.
    public void Assign(int handlerId, DateTime now)
    {
        if (AssignedToId != null || Status != CaseStatus.Submitted)
        {
            throw new ConflictException("Ärendet är redan taget");
        }

        AssignedToId = handlerId;
        AddEvent(handlerId, EventType.Assigned, CaseStatus.InProgress, null, now);
    }

    // Byter status och sparar alltid en händelse: vem, när, från och till.
    private void AddEvent(int userId, EventType type, CaseStatus newStatus, string? comment, DateTime now)
    {
        Events.Add(new CaseEvent
        {
            UserId = userId,
            EventType = type,
            FromStatus = Events.Count == 0 ? null : Status,
            ToStatus = newStatus,
            Comment = comment,
            CreatedAt = now,
        });
        Status = newStatus;
    }
}
