using PolestarArenden.Application.Cases;
using PolestarArenden.Domain.Entities;

namespace PolestarArenden.UnitTests;

// US-1.5 Se beslut och motivering
public class CaseMapperTests
{
    [Fact]
    public void Beslutet_och_handlaggarens_namn_foljer_med_till_verkstaden()
    {
        var now = new DateTime(2026, 12, 14, 14, 0, 0, DateTimeKind.Utc);
        var claim = ClaimCase.Submit(1, 1, "TESTVIN0000000099", "Modell 2", new DateOnly(2022, 5, 10),
            45000, "Fel", 8500, ClaimType.Warranty, false, now.AddHours(-3));
        claim.Assign(3, now.AddHours(-2));
        claim.Decide(3, DecisionOutcome.Rejected, null, "Täcks inte.", now);
        claim.Decision!.DecidedBy = new User { Id = 3, Name = "Aisha Hassan" };

        var dto = CaseMapper.ToDto(claim);

        Assert.Equal("Rejected", dto.Decision!.Outcome);
        Assert.Equal("Täcks inte.", dto.Decision.Motivation);
        Assert.Equal("Aisha Hassan", dto.Decision.DecidedByName);
        Assert.Equal(now, dto.Decision.DecidedAt);
        Assert.Equal("Rejected", CaseMapper.ToListItem(claim).DecisionOutcome);
    }

    // Komplettering Del B, punkt 5: teamledarens kommentar till handläggaren syns inte för verkstaden.
    private static ClaimCase ReturnedByTeamLead()
    {
        var now = new DateTime(2026, 12, 14, 14, 0, 0, DateTimeKind.Utc);
        var claim = ClaimCase.Submit(1, 1, "TESTVIN0000000099", "Modell 2", new DateOnly(2022, 5, 10),
            45000, "Fel", 30_000, ClaimType.Warranty, false, now.AddHours(-3));
        claim.Assign(3, now.AddHours(-2));
        claim.Decide(3, DecisionOutcome.Approved, null, "Täcks av garantin.", now);
        claim.ReturnByTeamLead(5, "Kontrollera kostnaden.", now.AddHours(1));
        return claim;
    }

    [Fact]
    public void Verkstaden_ser_inte_teamledarens_kommentar_eller_beslutet_som_skickades_tillbaka()
    {
        var events = CaseMapper.ToEventDtos(ReturnedByTeamLead(), forWorkshop: true);

        Assert.Null(events.Single(e => e.EventType == "TeamLeadReturned").Comment);
        Assert.Null(events.Single(e => e.EventType == "Decided").Comment);
    }

    [Fact]
    public void Handlaggaren_ser_teamledarens_kommentar_och_forsta_beslutet()
    {
        var events = CaseMapper.ToEventDtos(ReturnedByTeamLead(), forWorkshop: false);

        Assert.Equal("Kontrollera kostnaden.", events.Single(e => e.EventType == "TeamLeadReturned").Comment);
        Assert.Equal("Godkänt, 30 000 kr. Motivering: Täcks av garantin.", events.Single(e => e.EventType == "Decided").Comment);
    }

    [Fact]
    public void Verkstaden_ser_det_slutliga_beslutet_i_historiken()
    {
        var claim = ReturnedByTeamLead();
        claim.Decide(3, DecisionOutcome.PartiallyApproved, 15_000, "Halva kostnaden.", new DateTime(2026, 12, 14, 16, 0, 0, DateTimeKind.Utc));

        var decided = CaseMapper.ToEventDtos(claim, forWorkshop: true).Where(e => e.EventType == "Decided").ToList();

        Assert.Null(decided[0].Comment);
        Assert.Equal("Delvis godkänt, 15 000 kr. Motivering: Halva kostnaden.", decided[1].Comment);
    }
}
