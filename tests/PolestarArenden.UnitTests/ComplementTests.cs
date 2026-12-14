using PolestarArenden.Domain.Entities;
using PolestarArenden.Domain.Exceptions;

namespace PolestarArenden.UnitTests;

// US-1.4 Komplettera ärende
public class ComplementTests
{
    private const int Johan = 1;
    private const int Aisha = 3;
    private static readonly DateTime Now = new(2026, 12, 14, 14, 0, 0, DateTimeKind.Utc);

    private static ClaimCase WaitingCase()
    {
        var claim = ClaimCase.Submit(Johan, 1, "TESTVIN0000000099", "Modell 2", new DateOnly(2022, 5, 10),
            45000, "Fel", 8500, ClaimType.Warranty, false, Now.AddHours(-5));
        claim.Assign(Aisha, Now.AddHours(-4));
        claim.RequestInfo(Aisha, "Skicka felkoden.", Now.AddHours(-3));
        return claim;
    }

    [Fact]
    public void Komplettering_ger_status_under_handlaggning_och_nya_uppgifter()
    {
        var claim = WaitingCase();

        claim.Complement(Johan, "Fel. Felkod TEST-123.", 9000, 45100, "Här är felkoden.", Now);

        Assert.Equal(CaseStatus.InProgress, claim.Status);
        Assert.Equal(9000, claim.EstimatedCost);
        Assert.Equal("Fel. Felkod TEST-123.", claim.FaultDescription);
        Assert.Equal(Aisha, claim.AssignedToId);
        var ev = claim.Events.Last();
        Assert.Equal(EventType.Complemented, ev.EventType);
        Assert.Equal("Här är felkoden.", ev.Comment);
    }

    [Fact]
    public void Arende_som_inte_vantar_pa_komplettering_ger_konflikt()
    {
        var claim = ClaimCase.Submit(Johan, 1, "TESTVIN0000000099", "Modell 2", new DateOnly(2022, 5, 10),
            45000, "Fel", 8500, ClaimType.Warranty, false, Now);

        Assert.Throws<ConflictException>(() => claim.Complement(Johan, "Fel", 8500, 45000, "Svar", Now));
    }

    [Fact]
    public void Utan_svar_nekas()
    {
        var claim = WaitingCase();

        var ex = Assert.Throws<ValidationException>(() => claim.Complement(Johan, "Fel", 8500, 45000, " ", Now));

        Assert.Equal("Reply", ex.Field);
        Assert.Equal(CaseStatus.WaitingForWorkshop, claim.Status);
    }
}
