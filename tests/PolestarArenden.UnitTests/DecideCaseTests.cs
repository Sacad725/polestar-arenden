using PolestarArenden.Domain.Entities;
using PolestarArenden.Domain.Exceptions;

namespace PolestarArenden.UnitTests;

// US-2.3 Besluta med motivering och MB-4
public class DecideCaseTests
{
    private const int Aisha = 3;
    private static readonly DateTime Now = new(2026, 12, 14, 14, 0, 0, DateTimeKind.Utc);

    private static ClaimCase AssignedCase()
    {
        var claim = ClaimCase.Submit(1, 1, "TESTVIN0000000099", "Modell 2", new DateOnly(2022, 5, 10),
            45000, "Fel", 8500, ClaimType.Warranty, false, Now.AddHours(-5));
        claim.Assign(Aisha, Now.AddHours(-4));
        return claim;
    }

    [Fact]
    public void Beslut_sparas_och_status_blir_beslutat()
    {
        var claim = AssignedCase();

        claim.Decide(Aisha, DecisionOutcome.Approved, null, "Täcks av garantin.", Now);

        Assert.Equal(CaseStatus.Decided, claim.Status);
        Assert.Equal(DecisionOutcome.Approved, claim.Decision!.Outcome);
        Assert.Equal(Aisha, claim.Decision.DecidedById);
        Assert.Equal(EventType.Decided, claim.Events.Last().EventType);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Tom_motivering_nekas(string? motivation)
    {
        var claim = AssignedCase();

        var ex = Assert.Throws<ValidationException>(() => claim.Decide(Aisha, DecisionOutcome.Rejected, null, motivation, Now));

        Assert.Equal("Motivation", ex.Field);
        Assert.Null(claim.Decision);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(-100)]
    [InlineData(0)]
    [InlineData(8501)]
    public void Delvis_godkant_med_saknat_eller_fel_belopp_nekas(int? amount)
    {
        var claim = AssignedCase();

        var ex = Assert.Throws<ValidationException>(() =>
            claim.Decide(Aisha, DecisionOutcome.PartiallyApproved, amount, "Halva kostnaden.", Now));

        Assert.Equal("ApprovedAmount", ex.Field);
    }

    [Fact]
    public void Delvis_godkant_med_belopp_upp_till_kostnaden_ar_ok()
    {
        var claim = AssignedCase();

        claim.Decide(Aisha, DecisionOutcome.PartiallyApproved, 8500, "Hela beloppet men som goodwill.", Now);

        Assert.Equal(8500, claim.Decision!.ApprovedAmount);
    }

    [Fact]
    public void Redan_beslutat_arende_ger_konflikt()
    {
        var claim = AssignedCase();
        claim.Decide(Aisha, DecisionOutcome.Approved, null, "Ok.", Now);

        Assert.Throws<ConflictException>(() => claim.Decide(Aisha, DecisionOutcome.Rejected, null, "Ändrar mig.", Now));
        Assert.Equal(DecisionOutcome.Approved, claim.Decision!.Outcome);
    }

    [Fact]
    public void Annan_handlaggare_an_den_ansvariga_far_inte_besluta()
    {
        var claim = AssignedCase();

        Assert.Throws<ForbiddenException>(() => claim.Decide(4, DecisionOutcome.Approved, null, "Ok.", Now));
    }
}
