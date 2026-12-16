namespace PolestarArenden.Domain.Entities;

// Beslutet på ett ärende. Det finns inget sätt att ändra det i efterhand (kundsvar 6).
public class Decision
{
    public int Id { get; set; }
    public int CaseId { get; set; }
    public DecisionOutcome Outcome { get; set; }

    // Bara vid Delvis godkänt.
    public decimal? ApprovedAmount { get; set; }
    public string Motivation { get; set; } = "";
    public int DecidedById { get; set; }
    public User? DecidedBy { get; set; }
    public DateTime DecidedAt { get; set; }

    // US-3.6: bara vid belopp över 20 000 kr. Teamledaren som godkände och när.
    public int? ApprovedByTeamLeadId { get; set; }
    public User? ApprovedByTeamLead { get; set; }
    public DateTime? ApprovedByTeamLeadAt { get; set; }
}
