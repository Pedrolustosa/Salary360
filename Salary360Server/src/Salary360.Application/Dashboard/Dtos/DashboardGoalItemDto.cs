using Salary360.Application.Goals.Enums;
using Salary360.Domain.Enums;

namespace Salary360.Application.Dashboard.Dtos;

public sealed record DashboardGoalItemDto(
    Guid Id,
    string Name,
    decimal SavedAmount,
    decimal TargetAmount,
    decimal Progress,
    int DeadlineYear,
    int DeadlineMonth,
    GoalPace Pace,
    decimal RequiredPerMonth,
    CategoryColor ColorKey,
    CategoryIcon IconKey,
    bool IsCompleted,
    decimal PlannedThisMonth,
    decimal ContributedThisMonth,
    decimal PendingThisMonth);