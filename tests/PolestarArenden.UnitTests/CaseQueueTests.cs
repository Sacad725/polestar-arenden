using PolestarArenden.Application.Cases;
using PolestarArenden.Domain.Entities;

namespace PolestarArenden.UnitTests;

// US-1.3 Bilen står kvar och US-2.1 Kön i rätt ordning
public class CaseQueueTests
{
    private static ClaimCase Case(string number, bool staysAtWorkshop, int hoursAgo) => new()
    {
        CaseNumber = number,
        CarStaysAtWorkshop = staysAtWorkshop,
        SubmittedAt = new DateTime(2026, 12, 14, 12, 0, 0, DateTimeKind.Utc).AddHours(-hoursAgo),
    };

    [Fact]
    public void Bilen_star_kvar_hamnar_fore_arenden_utan_markering()
    {
        var old = Case("A-1", staysAtWorkshop: false, hoursAgo: 48);
        var staysNew = Case("A-2", staysAtWorkshop: true, hoursAgo: 1);

        var queue = CaseQueue.Order([old, staysNew]);

        Assert.Equal(["A-2", "A-1"], queue.Select(c => c.CaseNumber));
    }

    [Fact]
    public void Annars_aldst_forst()
    {
        var queue = CaseQueue.Order(
        [
            Case("A-3", false, 2),
            Case("A-1", false, 30),
            Case("A-4", true, 1),
            Case("A-2", true, 5),
        ]);

        Assert.Equal(["A-2", "A-4", "A-1", "A-3"], queue.Select(c => c.CaseNumber));
    }
}
