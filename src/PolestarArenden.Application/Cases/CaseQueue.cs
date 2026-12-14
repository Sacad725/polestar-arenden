using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Application.Cases;

// Kundsvar 8: gemensam kö. Ärenden där bilen står kvar först, sedan de äldsta först.
public static class CaseQueue
{
    public static List<ClaimCase> Order(IEnumerable<ClaimCase> cases) =>
        cases
            .OrderByDescending(c => c.CarStaysAtWorkshop)
            .ThenBy(c => c.SubmittedAt)
            .ToList();
}
