using PolestarArenden.Domain.Entities;

namespace PolestarArenden.UnitTests;

// US-3.2 Historik: varje steg sparar en händelse med vem, när och ny status.
public class HistoryTests
{
    [Fact]
    public void Hela_flodet_ger_en_handelse_per_steg()
    {
        var t = new DateTime(2026, 12, 14, 8, 0, 0, DateTimeKind.Utc);
        var claim = ClaimCase.Submit(1, 1, "TESTVIN0000000099", "Modell 2", new DateOnly(2022, 5, 10),
            45000, "Fel", 8500, ClaimType.Warranty, false, t);
        claim.Assign(3, t.AddHours(1));
        claim.RequestInfo(3, "Skicka felkoden.", t.AddHours(2));
        claim.Complement(1, "Fel", 8500, 45000, "Felkod TEST-123.", t.AddHours(3));
        claim.Decide(3, DecisionOutcome.Approved, null, "Ok.", t.AddHours(4));

        Assert.Equal(
            [EventType.Created, EventType.Assigned, EventType.InfoRequested, EventType.Complemented, EventType.Decided],
            claim.Events.Select(e => e.EventType));
        Assert.Equal([1, 3, 3, 1, 3], claim.Events.Select(e => e.UserId));
        Assert.Equal(
            [CaseStatus.Submitted, CaseStatus.InProgress, CaseStatus.WaitingForWorkshop, CaseStatus.InProgress, CaseStatus.Decided],
            claim.Events.Select(e => e.ToStatus));
        Assert.Equal(claim.Events.Select(e => e.CreatedAt).Order(), claim.Events.Select(e => e.CreatedAt));
    }
}
