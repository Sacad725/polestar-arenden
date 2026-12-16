using Microsoft.EntityFrameworkCore;
using PolestarArenden.Application.Cases;
using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Infrastructure.Data;

public class CaseRepository : ICaseRepository
{
    private readonly AppDbContext _db;

    public CaseRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<ClaimCase?> GetByIdAsync(int id) =>
        _db.ClaimCases
            .Include(c => c.Workshop)
            .Include(c => c.CreatedBy)
            .Include(c => c.AssignedTo)
            .Include(c => c.Decision).ThenInclude(d => d!.DecidedBy)
            .Include(c => c.Decision).ThenInclude(d => d!.ApprovedByTeamLead)
            .Include(c => c.Events.OrderBy(ev => ev.CreatedAt)).ThenInclude(ev => ev.User)
            .FirstOrDefaultAsync(c => c.Id == id);

    public Task<List<ClaimCase>> ListAsync(int? workshopId) =>
        _db.ClaimCases
            .Include(c => c.Workshop)
            .Include(c => c.AssignedTo)
            .Include(c => c.Decision)
            .Where(c => workshopId == null || c.WorkshopId == workshopId)
            .ToListAsync();

    public Task<List<ClaimCase>> ListUnassignedSubmittedAsync() =>
        _db.ClaimCases
            .Include(c => c.Workshop)
            .Where(c => c.Status == CaseStatus.Submitted && c.AssignedToId == null)
            .ToListAsync();

    public Task<List<ClaimCase>> ListWithEventsAsync() =>
        _db.ClaimCases
            .Include(c => c.Events)
            .Include(c => c.Decision).ThenInclude(d => d!.DecidedBy)
            .AsNoTracking()
            .ToListAsync();

    public async Task AddAsync(ClaimCase claim) => await _db.ClaimCases.AddAsync(claim);

    public void RemoveDecision(Decision decision) => _db.Decisions.Remove(decision);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
