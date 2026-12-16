using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Application.Cases;

public interface ICaseRepository
{
    Task<ClaimCase?> GetByIdAsync(int id);

    // workshopId = null betyder alla verkstäder.
    Task<List<ClaimCase>> ListAsync(int? workshopId);

    // Inskickade ärenden som ingen har tagit än.
    Task<List<ClaimCase>> ListUnassignedSubmittedAsync();

    // Alla ärenden med historik och beslut, för statistik.
    Task<List<ClaimCase>> ListWithEventsAsync();
    Task AddAsync(ClaimCase claim);

    // US-3.6: ett beslut som teamledaren skickar tillbaka tas bort, så att handläggaren kan besluta igen.
    void RemoveDecision(Decision decision);
    Task SaveChangesAsync();
}
