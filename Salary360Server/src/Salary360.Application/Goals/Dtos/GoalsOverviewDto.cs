using Salary360.Application.Goals.Enums;

namespace Salary360.Application.Goals.Dtos;

public sealed record GoalsOverviewDto(
    decimal TotalTarget,
    decimal TotalSaved,
    decimal OverallProgress,
    decimal RequiredMonthlyTotal,
    decimal PlannedThisMonthTotal,
    IReadOnlyDictionary<GoalPace, int> PaceCounts,
    decimal? NetAmount,
    decimal? RequiredPercentOfNet);
