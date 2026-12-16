namespace PolestarArenden.Domain.Entities;

public enum CaseStatus
{
    Submitted,          // Inskickat
    InProgress,         // Under handläggning
    WaitingForWorkshop, // Väntar på verkstad
    WaitingForTeamLead, // Väntar på teamledare
    Decided             // Beslutat
}

public enum ClaimType
{
    Warranty, // Garanti
    Goodwill
}

public enum DecisionOutcome
{
    Approved,          // Godkänt
    PartiallyApproved, // Delvis godkänt
    Rejected           // Avslaget
}

public enum EventType
{
    Created,       // Skapat
    Assigned,      // Taget
    InfoRequested, // Begärt komplettering
    Complemented,  // Kompletterat
    Decided,          // Beslutat
    TeamLeadApproved, // Teamledaren godkände (US-3.6)
    TeamLeadReturned  // Teamledaren skickade tillbaka till handläggaren (US-3.6)
}
