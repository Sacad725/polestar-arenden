using PolestarArenden.Application.Cases;
using PolestarArenden.Application.Common;
using PolestarArenden.Domain.Entities;

namespace PolestarArenden.UnitTests;

public class FakeClock(DateTime now) : IClock
{
    public DateTime UtcNow { get; set; } = now;
}

// Ärenden i minnet i stället för databas.
public class FakeCaseRepository : ICaseRepository
{
    public List<ClaimCase> Cases { get; } = new();

    public Task<ClaimCase?> GetByIdAsync(int id) => Task.FromResult(Cases.FirstOrDefault(c => c.Id == id));

    public Task AddAsync(ClaimCase claim)
    {
        claim.Id = Cases.Count + 1;
        Cases.Add(claim);
        return Task.CompletedTask;
    }

    public Task<List<ClaimCase>> ListAsync(int? workshopId) =>
        Task.FromResult(Cases.Where(c => workshopId == null || c.WorkshopId == workshopId).ToList());

    public Task<List<ClaimCase>> ListUnassignedSubmittedAsync() =>
        Task.FromResult(Cases.Where(c => c.Status == CaseStatus.Submitted && c.AssignedToId == null).ToList());

    public Task<List<ClaimCase>> ListWithEventsAsync() => Task.FromResult(Cases.ToList());

    public List<Decision> RemovedDecisions { get; } = new();

    public void RemoveDecision(Decision decision) => RemovedDecisions.Add(decision);

    public Task SaveChangesAsync() => Task.CompletedTask;
}
