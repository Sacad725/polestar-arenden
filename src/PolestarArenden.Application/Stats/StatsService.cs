using PolestarArenden.Application.Cases;
using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Application.Stats;

public class StatsService
{
    private readonly ICaseRepository _cases;

    public StatsService(ICaseRepository cases)
    {
        _cases = cases;
    }

    // US-3.1 Se beslutstid. Mätvärde 1 och 2 från 06-teknisk-plan.
    public async Task<DecisionTimeStatsDto> GetDecisionTimeAsync()
    {
        var all = await _cases.ListWithEventsAsync();
        var times = all
            .Where(c => c.Status == CaseStatus.Decided)
            .Select(c => DecisionTimeCalculator.WorkingDays(c.Events))
            .ToList();
        var sentBack = all.Count(c => c.Events.Any(e => e.EventType == EventType.InfoRequested));

        return new DecisionTimeStatsDto(
            times.Count,
            times.Count == 0 ? null : Math.Round(times.Average(), 2),
            times.Count == 0 ? null : Math.Round(DecisionTimeCalculator.Median(times), 2),
            times.Count == 0 ? null : Math.Round(times.Count(t => t <= DecisionTimeCalculator.GoalDays) / (double)times.Count, 3),
            DecisionTimeCalculator.GoalDays,
            all.Count,
            all.Count == 0 ? null : Math.Round(sentBack / (double)all.Count, 3));
    }

    // US-3.5 Beslutstid per handläggare.
    public async Task<List<HandlerStatsDto>> GetPerHandlerAsync()
    {
        var decided = (await _cases.ListWithEventsAsync())
            .Where(c => c.Status == CaseStatus.Decided && c.Decision?.DecidedBy != null);

        return decided
            .GroupBy(c => c.Decision!.DecidedBy!.Name)
            .Select(g =>
            {
                var times = g.Select(c => DecisionTimeCalculator.WorkingDays(c.Events)).ToList();
                return new HandlerStatsDto(
                    g.Key,
                    times.Count,
                    Math.Round(times.Average(), 2),
                    Math.Round(times.Count(t => t <= DecisionTimeCalculator.GoalDays) / (double)times.Count, 3));
            })
            .OrderBy(h => h.HandlerName)
            .ToList();
    }
}
