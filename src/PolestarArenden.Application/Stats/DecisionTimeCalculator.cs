using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Application.Stats;

// Beslutstid enligt 06-teknisk-plan: tiden i Inskickat, Under handläggning och Väntar på teamledare,
// räknat i vardagar (mån–fre). Tiden i Väntar på verkstad räknas inte (kundsvar 4 och 7).
// Tiderna är i UTC.
public static class DecisionTimeCalculator
{
    private static readonly HashSet<CaseStatus> CountedStatuses =
        [CaseStatus.Submitted, CaseStatus.InProgress, CaseStatus.WaitingForTeamLead];

    public const double GoalDays = 2.0;

    // Beslutstid i arbetsdagar för ett beslutat ärende.
    public static double WorkingDays(IEnumerable<CaseEvent> events)
    {
        var ordered = events.OrderBy(e => e.CreatedAt).ThenBy(e => e.Id).ToList();
        var total = 0.0;

        // Varje händelse sätter en ny status som gäller fram till nästa händelse.
        for (var i = 0; i < ordered.Count - 1; i++)
        {
            if (CountedStatuses.Contains(ordered[i].ToStatus))
            {
                total += WeekdayDays(ordered[i].CreatedAt, ordered[i + 1].CreatedAt);
            }
        }

        return total;
    }

    // Antal dagar mellan två tider, där lördag och söndag inte räknas.
    public static double WeekdayDays(DateTime from, DateTime to)
    {
        var total = 0.0;
        var cursor = from;
        while (cursor < to)
        {
            var nextMidnight = cursor.Date.AddDays(1);
            var end = nextMidnight < to ? nextMidnight : to;
            if (cursor.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
            {
                total += (end - cursor).TotalDays;
            }
            cursor = end;
        }
        return total;
    }

    public static double Median(IReadOnlyList<double> values)
    {
        var sorted = values.Order().ToList();
        var mid = sorted.Count / 2;
        return sorted.Count % 2 == 1 ? sorted[mid] : (sorted[mid - 1] + sorted[mid]) / 2;
    }
}
