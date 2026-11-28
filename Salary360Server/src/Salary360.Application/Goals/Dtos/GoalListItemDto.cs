using Salary360.Application.Goals.Enums;
using Salary360.Domain.Enums;

namespace Salary360.Application.Goals.Dtos;

public sealed record GoalListItemDto(
    Guid Id,
    string Name,
    GoalType Type,
    decimal TargetAmount,
    decimal InitialAmount,
    decimal SavedAmount,
    decimal Progress,
    decimal RemainingAmount,
    int StartYear,
    int StartMonth,
    int DeadlineYear,
    int DeadlineMonth,
    int MonthsRemaining,
    decimal RequiredPerMonth,
    GoalPace Pace,
    CategoryColor ColorKey,
    CategoryIcon IconKey,
    bool IsArchived,
    bool IsCompleted,
    decimal PlannedThisMonth,
    decimal ContributedThisMonth,
    decimal PendingThisMonth);
