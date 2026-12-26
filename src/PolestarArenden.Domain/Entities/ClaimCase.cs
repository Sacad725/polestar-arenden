using PolestarArenden.Domain.Exceptions;

namespace PolestarArenden.Domain.Entities;

// Ett ärende om garanti eller goodwill från en verkstad.
public class ClaimCase
{
    // US-3.6: belopp över 20 000 kr kräver teamledarens godkännande (kundens svar i tråden).
    public const decimal TeamLeadLimit = 20_000m;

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

    public Decision? Decision { get; set; }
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


    // US-2.3 Besluta med motivering. Kontrollerna följer acceptanskriterierna och MB-4.
    public void Decide(int handlerId, DecisionOutcome outcome, decimal? approvedAmount, string? motivation, DateTime now)
    {
        if (Status == CaseStatus.Decided)
        {
            throw new ConflictException("Ärendet är redan beslutat");
        }
        if (AssignedToId != handlerId)
        {
            throw new ForbiddenException("Bara den ansvariga handläggaren kan besluta");
        }
        if (Status == CaseStatus.WaitingForTeamLead)
        {
            throw new ConflictException("Ärendet väntar på teamledaren");
        }
        if (Status != CaseStatus.InProgress)
        {
            throw new ConflictException("Ärendet kan inte beslutas när det väntar på verkstaden");
        }
        if (string.IsNullOrWhiteSpace(motivation))
        {
            throw new ValidationException("Motivation", "Motivering måste fyllas i");
        }
        if (outcome == DecisionOutcome.PartiallyApproved)
        {
            if (approvedAmount == null)
            {
                throw new ValidationException("ApprovedAmount", "Belopp måste fyllas i vid delvis godkänt");
            }
            if (approvedAmount <= 0 || approvedAmount > EstimatedCost)
            {
                throw new ValidationException("ApprovedAmount", "Beloppet måste vara större än 0 och högst den uppskattade kostnaden");
            }
        }

        FinalType = ProposedType;
        Decision = new Decision
        {
            Outcome = outcome,
            ApprovedAmount = outcome == DecisionOutcome.PartiallyApproved ? approvedAmount : null,
            Motivation = motivation.Trim(),
            DecidedById = handlerId,
            DecidedAt = now,
        };

        // US-3.6: över 20 000 kr väntar beslutet på teamledaren innan det blir Beslutat.
        var newStatus = NeedsTeamLead(outcome, approvedAmount) ? CaseStatus.WaitingForTeamLead : CaseStatus.Decided;

        // Utfall, belopp och motivering sparas i historiken. Då finns beslutet kvar även om teamledaren skickar tillbaka.
        AddEvent(handlerId, EventType.Decided, newStatus, DecisionText(outcome, approvedAmount, Decision.Motivation), now);
    }

    // Texten i historiken, till exempel: "Godkänt, 30 000 kr. Motivering: Täcks av garantin."
    private string DecisionText(DecisionOutcome outcome, decimal? approvedAmount, string motivation)
    {
        var result = outcome switch
        {
            DecisionOutcome.Approved => $"Godkänt, {FormatKr(EstimatedCost)}",
            DecisionOutcome.PartiallyApproved => $"Delvis godkänt, {FormatKr(approvedAmount ?? 0)}",
            _ => "Avslaget",
        };
        return $"{result}. Motivering: {motivation}";
    }

    // 30000 blir "30 000 kr".
    private static string FormatKr(decimal amount) =>
        amount.ToString("#,0", System.Globalization.CultureInfo.InvariantCulture).Replace(",", " ") + " kr";

    // Beloppet som Polestar betalar: hela kostnaden vid Godkänt, beloppet vid Delvis godkänt, inget vid Avslaget.
    private bool NeedsTeamLead(DecisionOutcome outcome, decimal? approvedAmount)
    {
        var amount = outcome switch
        {
            DecisionOutcome.Approved => EstimatedCost,
            DecisionOutcome.PartiallyApproved => approvedAmount ?? 0,
            _ => 0,
        };
        return amount > TeamLeadLimit;
    }


    // US-3.6 Teamledaren godkänner ett stort belopp. Beslutet blir klart och teamledarens namn sparas.
    public void ApproveByTeamLead(int teamLeadId, DateTime now)
    {
        if (Status != CaseStatus.WaitingForTeamLead || Decision == null)
        {
            throw new ConflictException("Ärendet väntar inte på teamledaren");
        }

        Decision.ApprovedByTeamLeadId = teamLeadId;
        Decision.ApprovedByTeamLeadAt = now;
        AddEvent(teamLeadId, EventType.TeamLeadApproved, CaseStatus.Decided, null, now);
    }


    // US-3.6 och UC-6 alternativt flöde: teamledaren skickar tillbaka. Ärendet går tillbaka till samma handläggare,
    // som kan besluta igen. Returnerar beslutet som ska tas bort från ärendet. Det första beslutets utfall,
    // belopp och motivering finns kvar i historiken (händelsen "Beslutade").
    public Decision ReturnByTeamLead(int teamLeadId, string? comment, DateTime now)
    {
        if (Status != CaseStatus.WaitingForTeamLead || Decision == null)
        {
            throw new ConflictException("Ärendet väntar inte på teamledaren");
        }

        var removed = Decision;
        Decision = null;
        FinalType = null;
        AddEvent(teamLeadId, EventType.TeamLeadReturned, CaseStatus.InProgress,
            string.IsNullOrWhiteSpace(comment) ? null : comment.Trim(), now);
        return removed;
    }


    // US-2.4 Handläggaren skickar tillbaka ärendet till verkstaden. Klockan pausas (kundsvar 4).
    public void RequestInfo(int handlerId, string? comment, DateTime now)
    {
        if (AssignedToId != handlerId)
        {
            throw new ForbiddenException("Bara den ansvariga handläggaren kan begära komplettering");
        }
        if (Status != CaseStatus.InProgress)
        {
            throw new ConflictException("Ärendet är inte under handläggning");
        }
        if (string.IsNullOrWhiteSpace(comment))
        {
            throw new ValidationException("Comment", "Skriv vad som saknas");
        }

        AddEvent(handlerId, EventType.InfoRequested, CaseStatus.WaitingForWorkshop, comment.Trim(), now);
    }


    // US-1.4 Verkstaden kompletterar. Ärendet går tillbaka till samma handläggare och klockan startar igen.
    public void Complement(int userId, string faultDescription, decimal estimatedCost, int mileageKm, string? reply, DateTime now)
    {
        if (Status != CaseStatus.WaitingForWorkshop)
        {
            throw new ConflictException("Ärendet väntar inte på komplettering");
        }
        if (string.IsNullOrWhiteSpace(reply))
        {
            throw new ValidationException("Reply", "Skriv ett svar till handläggaren");
        }

        FaultDescription = faultDescription.Trim();
        EstimatedCost = estimatedCost;
        MileageKm = mileageKm;
        AddEvent(userId, EventType.Complemented, CaseStatus.InProgress, reply.Trim(), now);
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
