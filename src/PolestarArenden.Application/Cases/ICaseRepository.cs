using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Application.Cases;

public interface ICaseRepository
{
    Task<ClaimCase?> GetByIdAsync(int id);

    // workshopId = null betyder alla verkstäder.
    Task<List<ClaimCase>> ListAsync(int? workshopId);
    Task AddAsync(ClaimCase claim);
    Task SaveChangesAsync();
}
