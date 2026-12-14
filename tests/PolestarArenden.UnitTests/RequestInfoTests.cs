using PolestarArenden.Domain.Entities;
using PolestarArenden.Domain.Exceptions;

namespace PolestarArenden.UnitTests;

// US-2.4 Begära komplettering
public class RequestInfoTests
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
    public void Status_blir_vantar_pa_verkstad_och_texten_sparas()
    {
        var claim = AssignedCase();

        claim.RequestInfo(Aisha, "Skicka felkoden.", Now);

        Assert.Equal(CaseStatus.WaitingForWorkshop, claim.Status);
        var ev = claim.Events.Last();
        Assert.Equal(EventType.InfoRequested, ev.EventType);
        Assert.Equal("Skicka felkoden.", ev.Comment);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Utan_text_om_vad_som_saknas_nekas(string comment)
    {
        var claim = AssignedCase();

        var ex = Assert.Throws<ValidationException>(() => claim.RequestInfo(Aisha, comment, Now));

        Assert.Equal("Comment", ex.Field);
        Assert.Equal(CaseStatus.InProgress, claim.Status);
    }

    [Fact]
    public void Kan_inte_besluta_medan_arendet_vantar_pa_verkstaden()
    {
        var claim = AssignedCase();
        claim.RequestInfo(Aisha, "Skicka felkoden.", Now);

        Assert.Throws<ConflictException>(() => claim.Decide(Aisha, DecisionOutcome.Approved, null, "Ok.", Now));
    }
}
