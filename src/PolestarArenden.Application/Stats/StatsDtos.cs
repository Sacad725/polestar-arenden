namespace PolestarArenden.Application.Stats;

// US-3.1 Beslutstid. Andelar är mellan 0 och 1. Null om det inte finns några beslut än.
public record DecisionTimeStatsDto(
    int DecidedCount,
    double? AverageDays,
    double? MedianDays,
    double? ShareWithinGoal,
    double GoalDays,
    int SubmittedCount,
    double? ShareSentBackForInfo);
