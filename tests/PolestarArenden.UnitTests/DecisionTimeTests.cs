using PolestarArenden.Application.Stats;
using PolestarArenden.Domain.Entities;

namespace PolestarArenden.UnitTests;

// US-3.1 Se beslutstid
public class DecisionTimeTests
{
    // 2026-12-11 är en fredag.
    private static readonly DateTime Friday = new(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc);

    private static ClaimCase SubmittedAt(DateTime t) =>
        ClaimCase.Submit(1, 1, "TESTVIN0000000099", "Modell 2", new DateOnly(2022, 5, 10),
            45000, "Fel", 8500, ClaimType.Warranty, false, t);

    [Fact]
    public void Skapat_fredag_och_beslutat_mandag_raknar_inte_helgen()
    {
        var claim = SubmittedAt(Friday);                 // fre 10:00
        claim.Assign(3, Friday.AddHours(2));             // fre 12:00
        claim.Decide(3, DecisionOutcome.Approved, null, "Ok.", Friday.AddDays(3)); // mån 10:00

        var days = DecisionTimeCalculator.WorkingDays(claim.Events);

        // fre 10–24 = 14 tim, mån 0–10 = 10 tim, totalt 24 tim = 1 arbetsdag.
        Assert.Equal(1.0, days, precision: 6);
    }

    [Fact]
    public void Tre_dagar_hos_verkstaden_raknas_inte()
    {
        var monday = new DateTime(2026, 12, 14, 8, 0, 0, DateTimeKind.Utc);
        var claim = SubmittedAt(monday);
        claim.Assign(3, monday.AddHours(2));
        claim.RequestInfo(3, "Skicka felkoden.", monday.AddHours(4));                // mån 12:00
        claim.Complement(1, "Fel", 8500, 45000, "Felkod TEST-123.", monday.AddDays(3).AddHours(4)); // tors 12:00
        claim.Decide(3, DecisionOutcome.Approved, null, "Ok.", monday.AddDays(3).AddHours(6));      // tors 14:00

        var days = DecisionTimeCalculator.WorkingDays(claim.Events);

        // 4 tim före kompletteringen + 2 tim efter = 6 tim. De 3 dagarna hos verkstaden räknas inte.
        Assert.Equal(6.0 / 24, days, precision: 6);
    }

    [Fact]
    public void Tid_pa_lordag_och_sondag_raknas_inte()
    {
        var saturday = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc);

        Assert.Equal(0, DecisionTimeCalculator.WeekdayDays(saturday, saturday.AddDays(2)));
    }

    [Fact]
    public void Median_for_jamnt_och_udda_antal()
    {
        Assert.Equal(2.0, DecisionTimeCalculator.Median([3.0, 1.0, 2.0]));
        Assert.Equal(1.5, DecisionTimeCalculator.Median([1.0, 2.0]));
    }

    [Fact]
    public async Task Statistiken_ger_genomsnitt_median_och_andel_inom_tva_dagar()
    {
        var repo = new FakeCaseRepository();
        var monday = new DateTime(2026, 12, 14, 8, 0, 0, DateTimeKind.Utc);
        foreach (var hours in new[] { 12, 24, 72 }) // 0,5, 1 och 3 arbetsdagar
        {
            var claim = SubmittedAt(monday);
            claim.Assign(3, monday);
            claim.Decide(3, DecisionOutcome.Approved, null, "Ok.", monday.AddHours(hours));
            await repo.AddAsync(claim);
        }
        var waiting = SubmittedAt(monday);
        waiting.Assign(3, monday);
        waiting.RequestInfo(3, "Skicka felkoden.", monday.AddHours(1));
        await repo.AddAsync(waiting);

        var stats = await new StatsService(repo).GetDecisionTimeAsync();

        Assert.Equal(3, stats.DecidedCount);
        Assert.Equal(1.5, stats.AverageDays);
        Assert.Equal(1.0, stats.MedianDays);
        Assert.Equal(0.667, stats.ShareWithinGoal);
        Assert.Equal(4, stats.SubmittedCount);
        Assert.Equal(0.25, stats.ShareSentBackForInfo);
    }
}

// US-3.5 Beslutstid per handläggare
public class PerHandlerStatsTests
{
    [Fact]
    public async Task Beslutstid_raknas_per_handlaggare()
    {
        var repo = new FakeCaseRepository();
        var monday = new DateTime(2026, 12, 14, 8, 0, 0, DateTimeKind.Utc);
        var aisha = new User { Id = 3, Name = "Aisha Hassan" };
        var omar = new User { Id = 4, Name = "Omar Nilsson" };
        foreach (var (handler, hours) in new[] { (aisha, 12), (aisha, 36), (omar, 72) })
        {
            var claim = ClaimCase.Submit(1, 1, "TESTVIN0000000099", "Modell 2", new DateOnly(2022, 5, 10),
                45000, "Fel", 8500, ClaimType.Warranty, false, monday);
            claim.Assign(handler.Id, monday);
            claim.Decide(handler.Id, DecisionOutcome.Approved, null, "Ok.", monday.AddHours(hours));
            claim.Decision!.DecidedBy = handler;
            await repo.AddAsync(claim);
        }

        var stats = await new StatsService(repo).GetPerHandlerAsync();

        Assert.Equal(["Aisha Hassan", "Omar Nilsson"], stats.Select(s => s.HandlerName));
        Assert.Equal(1.0, stats[0].AverageDays);   // (0,5 + 1,5) / 2
        Assert.Equal(1.0, stats[0].ShareWithinGoal);
        Assert.Equal(3.0, stats[1].AverageDays);
        Assert.Equal(0.0, stats[1].ShareWithinGoal);
    }
}
