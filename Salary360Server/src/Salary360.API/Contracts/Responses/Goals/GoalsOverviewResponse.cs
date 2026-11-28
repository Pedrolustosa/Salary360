using Salary360.Application.Goals.Enums;

namespace Salary360.API.Contracts.Responses.Goals;

public sealed record GoalsOverviewResponse(
    decimal TotalTarget,
    decimal TotalSaved,
    decimal OverallProgress,
    decimal RequiredMonthlyTotal,
    decimal PlannedThisMonthTotal,
    IReadOnlyDictionary<GoalPace, int> PaceCounts,
    decimal? NetAmount,
    decimal? RequiredPercentOfNet);
