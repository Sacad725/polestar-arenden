using PolestarArenden.Domain.Entities;
using PolestarArenden.Domain.Exceptions;

namespace PolestarArenden.UnitTests;

// US-3.6 Godkänna stort belopp: över 20 000 kr väntar beslutet på teamledaren.
public class TeamLeadApprovalTests
{
    private const int Aisha = 3;
    private const int Charlie = 5;
    private static readonly DateTime Now = new(2026, 12, 14, 14, 0, 0, DateTimeKind.Utc);

    private static ClaimCase AssignedCase(decimal cost)
    {
        var claim = ClaimCase.Submit(1, 1, "TESTVIN0000000099", "Modell 2", new DateOnly(2022, 5, 10),
            45000, "Fel", cost, ClaimType.Warranty, false, Now.AddHours(-5));
        claim.Assign(Aisha, Now.AddHours(-4));
        return claim;
    }

    [Fact]
    public void Godkant_over_20000_kr_vantar_pa_teamledaren()
    {
        var claim = AssignedCase(25_000);

        claim.Decide(Aisha, DecisionOutcome.Approved, null, "Täcks av garantin.", Now);

        Assert.Equal(CaseStatus.WaitingForTeamLead, claim.Status);
        Assert.NotNull(claim.Decision);
    }

    [Fact]
    public void Exakt_20000_kr_blir_beslutat_direkt()
    {
        var claim = AssignedCase(20_000);

        claim.Decide(Aisha, DecisionOutcome.Approved, null, "Täcks av garantin.", Now);

        Assert.Equal(CaseStatus.Decided, claim.Status);
    }

    [Theory]
    [InlineData(20_001, CaseStatus.WaitingForTeamLead)]
    [InlineData(15_000, CaseStatus.Decided)]
    public void Delvis_godkant_raknar_pa_beloppet_som_betalas(int amount, CaseStatus expected)
    {
        var claim = AssignedCase(30_000);

        claim.Decide(Aisha, DecisionOutcome.PartiallyApproved, amount, "Del av kostnaden.", Now);

        Assert.Equal(expected, claim.Status);
    }

    [Fact]
    public void Avslaget_behover_inte_teamledaren()
    {
        var claim = AssignedCase(50_000);

        claim.Decide(Aisha, DecisionOutcome.Rejected, null, "Täcks inte.", Now);

        Assert.Equal(CaseStatus.Decided, claim.Status);
    }

    [Fact]
    public void Teamledaren_godkanner_och_namnet_sparas()
    {
        var claim = AssignedCase(25_000);
        claim.Decide(Aisha, DecisionOutcome.Approved, null, "Täcks av garantin.", Now);

        claim.ApproveByTeamLead(Charlie, Now.AddHours(1));

        Assert.Equal(CaseStatus.Decided, claim.Status);
        Assert.Equal(Charlie, claim.Decision!.ApprovedByTeamLeadId);
        Assert.Equal(EventType.TeamLeadApproved, claim.Events.Last().EventType);
        Assert.Equal(Charlie, claim.Events.Last().UserId);
    }

    [Fact]
    public void Teamledaren_skickar_tillbaka_och_handlaggaren_kan_besluta_igen()
    {
        var claim = AssignedCase(25_000);
        claim.Decide(Aisha, DecisionOutcome.Approved, null, "Täcks av garantin.", Now);

        claim.ReturnByTeamLead(Charlie, "Kontrollera kostnaden.", Now.AddHours(1));

        Assert.Equal(CaseStatus.InProgress, claim.Status);
        Assert.Null(claim.Decision);
        Assert.Equal(Aisha, claim.AssignedToId);
        Assert.Equal("Kontrollera kostnaden.", claim.Events.Last().Comment);

        claim.Decide(Aisha, DecisionOutcome.PartiallyApproved, 15_000, "Halva kostnaden.", Now.AddHours(2));
        Assert.Equal(CaseStatus.Decided, claim.Status);
    }

    // Komplettering Del B, punkt 4: det första beslutet får inte försvinna när teamledaren skickar tillbaka.
    [Fact]
    public void Forsta_beslutet_finns_kvar_i_historiken_nar_teamledaren_skickar_tillbaka()
    {
        var claim = AssignedCase(30_000);
        claim.Decide(Aisha, DecisionOutcome.Approved, null, "Täcks av garantin.", Now);

        claim.ReturnByTeamLead(Charlie, "Kontrollera kostnaden.", Now.AddHours(1));

        var first = claim.Events.Single(e => e.EventType == EventType.Decided);
        Assert.Equal(Aisha, first.UserId);
        Assert.Equal("Godkänt, 30 000 kr. Motivering: Täcks av garantin.", first.Comment);
    }

    [Theory]
    [InlineData(DecisionOutcome.PartiallyApproved, 12_500, "Delvis godkänt, 12 500 kr. Motivering: Del av kostnaden.")]
    [InlineData(DecisionOutcome.Rejected, null, "Avslaget. Motivering: Del av kostnaden.")]
    public void Historiken_far_utfall_belopp_och_motivering(DecisionOutcome outcome, int? amount, string expected)
    {
        var claim = AssignedCase(30_000);

        claim.Decide(Aisha, outcome, amount, "Del av kostnaden.", Now);

        Assert.Equal(expected, claim.Events.Last().Comment);
    }

    [Fact]
    public void Godkanna_ett_arende_som_inte_vantar_nekas()
    {
        var claim = AssignedCase(8_500);
        claim.Decide(Aisha, DecisionOutcome.Approved, null, "Täcks av garantin.", Now);

        Assert.Throws<ConflictException>(() => claim.ApproveByTeamLead(Charlie, Now.AddHours(1)));
    }

    [Fact]
    public void Handlaggaren_kan_inte_besluta_igen_medan_det_vantar()
    {
        var claim = AssignedCase(25_000);
        claim.Decide(Aisha, DecisionOutcome.Approved, null, "Täcks av garantin.", Now);

        Assert.Throws<ConflictException>(() =>
            claim.Decide(Aisha, DecisionOutcome.Rejected, null, "Nej.", Now.AddHours(1)));
    }
}
