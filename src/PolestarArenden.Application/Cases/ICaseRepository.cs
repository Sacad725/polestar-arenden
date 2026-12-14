using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Application.Cases;

public interface ICaseRepository
{
    Task<ClaimCase?> GetByIdAsync(int id);
    Task AddAsync(ClaimCase claim);
    Task SaveChangesAsync();
}
