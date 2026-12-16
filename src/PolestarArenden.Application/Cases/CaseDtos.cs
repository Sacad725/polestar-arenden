using System.ComponentModel.DataAnnotations;
using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Application.Cases;

// US-1.1: det verkstaden fyller i. Fälten är nullable så att ett saknat fält ger 400.
public class CreateCaseRequest
{
    [Required(ErrorMessage = "Chassinummer måste fyllas i")]
    [StringLength(17, MinimumLength = 17, ErrorMessage = "Chassinummer ska vara 17 tecken")]
    public string? Vin { get; set; }

    [Required(ErrorMessage = "Bilmodell måste fyllas i")]
    [MaxLength(50)]
    public string? CarModel { get; set; }

    [Required(ErrorMessage = "Första registrering måste fyllas i")]
    public DateOnly? FirstRegistrationDate { get; set; }

    [Required(ErrorMessage = "Mätarställning måste fyllas i")]
    [Range(0, 2_000_000, ErrorMessage = "Mätarställning får inte vara negativ")]
    public int? MileageKm { get; set; }

    [Required(ErrorMessage = "Felbeskrivning måste fyllas i")]
    [MaxLength(2000, ErrorMessage = "Felbeskrivningen är för lång")]
    public string? FaultDescription { get; set; }

    [Required(ErrorMessage = "Uppskattad kostnad måste fyllas i")]
    [Range(0, 10_000_000, ErrorMessage = "Kostnaden får inte vara negativ")]
    public decimal? EstimatedCost { get; set; }

    [Required(ErrorMessage = "Typ måste väljas")]
    public ClaimType? ProposedType { get; set; }

    // US-1.3. Inte obligatoriskt, false om det inte skickas.
    public bool CarStaysAtWorkshop { get; set; }
}

public record CaseDto(
    int Id,
    string CaseNumber,
    string WorkshopName,
    string CreatedByName,
    string? AssignedToName,
    string Vin,
    string CarModel,
    DateOnly FirstRegistrationDate,
    int MileageKm,
    string FaultDescription,
    decimal EstimatedCost,
    string ProposedType,
    bool CarStaysAtWorkshop,
    string Status,
    DateTime SubmittedAt,
    DecisionDto? Decision,
    string? InfoRequest);

// En rad i listan över ärenden (US-1.2).
public record CaseListItemDto(
    int Id,
    string CaseNumber,
    string WorkshopName,
    string CarModel,
    string ProposedType,
    string Status,
    bool CarStaysAtWorkshop,
    string? AssignedToName,
    DateTime SubmittedAt,
    string? DecisionOutcome);

// US-2.3: handläggarens beslut.
public class DecideRequest
{
    [Required(ErrorMessage = "Beslut måste väljas")]
    public DecisionOutcome? Outcome { get; set; }

    public decimal? ApprovedAmount { get; set; }

    [Required(ErrorMessage = "Motivering måste fyllas i")]
    [MaxLength(2000, ErrorMessage = "Motiveringen är för lång")]
    public string? Motivation { get; set; }
}

public record DecisionDto(string Outcome, decimal? ApprovedAmount, string Motivation, string DecidedByName, DateTime DecidedAt,
    string? ApprovedByTeamLeadName = null, DateTime? ApprovedByTeamLeadAt = null);

// US-3.6: teamledaren godkänner (true) eller skickar tillbaka (false). Kommentaren är frivillig.
public class TeamLeadApprovalRequest
{
    [Required(ErrorMessage = "Välj godkänn eller skicka tillbaka")]
    public bool? Approve { get; set; }

    [MaxLength(2000, ErrorMessage = "Kommentaren är för lång")]
    public string? Comment { get; set; }
}

// US-2.4: vad handläggaren behöver från verkstaden.
public class RequestInfoRequest
{
    [Required(ErrorMessage = "Skriv vad som saknas")]
    [MaxLength(2000, ErrorMessage = "Texten är för lång")]
    public string? Comment { get; set; }
}

// US-1.4: verkstadens komplettering. Uppgifterna kan ändras, och ett svar måste skrivas.
public class ComplementRequest
{
    [Required(ErrorMessage = "Felbeskrivning måste fyllas i")]
    [MaxLength(2000, ErrorMessage = "Felbeskrivningen är för lång")]
    public string? FaultDescription { get; set; }

    [Required(ErrorMessage = "Uppskattad kostnad måste fyllas i")]
    [Range(0, 10_000_000, ErrorMessage = "Kostnaden får inte vara negativ")]
    public decimal? EstimatedCost { get; set; }

    [Required(ErrorMessage = "Mätarställning måste fyllas i")]
    [Range(0, 2_000_000, ErrorMessage = "Mätarställning får inte vara negativ")]
    public int? MileageKm { get; set; }

    [Required(ErrorMessage = "Skriv ett svar till handläggaren")]
    [MaxLength(2000, ErrorMessage = "Svaret är för långt")]
    public string? Reply { get; set; }
}

// US-3.2: en händelse i tidslinjen.
public record CaseEventDto(
    DateTime CreatedAt,
    string UserName,
    string UserRole,
    string EventType,
    string? FromStatus,
    string ToStatus,
    string? Comment);
