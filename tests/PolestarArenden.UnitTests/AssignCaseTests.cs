using PolestarArenden.Domain.Entities;
using PolestarArenden.Domain.Exceptions;

namespace PolestarArenden.UnitTests;

// US-2.2 Ta ett ärende
public class AssignCaseTests
{
    private static readonly DateTime Now = new(2026, 12, 14, 10, 0, 0, DateTimeKind.Utc);

    private static ClaimCase NewCase() =>
        ClaimCase.Submit(1, 1, "TESTVIN0000000099", "Modell 2", new DateOnly(2022, 5, 10),
            45000, "Fel", 8500, ClaimType.Warranty, false, Now.AddHours(-2));

    [Fact]
    public void Handlaggaren_blir_ansvarig_och_status_blir_under_handlaggning()
    {
        var claim = NewCase();

        claim.Assign(3, Now);

        Assert.Equal(3, claim.AssignedToId);
        Assert.Equal(CaseStatus.InProgress, claim.Status);
        var ev = claim.Events.Last();
        Assert.Equal(EventType.Assigned, ev.EventType);
        Assert.Equal(CaseStatus.Submitted, ev.FromStatus);
        Assert.Equal(CaseStatus.InProgress, ev.ToStatus);
    }

    [Fact]
    public void Redan_taget_arende_ger_konflikt()
    {
        var claim = NewCase();
        claim.Assign(3, Now);

        var ex = Assert.Throws<ConflictException>(() => claim.Assign(4, Now));

        Assert.Equal("Ärendet är redan taget", ex.Message);
        Assert.Equal(3, claim.AssignedToId);
    }
}
