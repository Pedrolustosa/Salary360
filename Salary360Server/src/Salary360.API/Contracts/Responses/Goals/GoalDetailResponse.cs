using Salary360.Application.Goals.Enums;
using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Goals;

public sealed record GoalDetailResponse(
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
    string? Notes,
    bool IsArchived,
    bool IsCompleted,
    decimal PlannedThisMonth,
    decimal ContributedThisMonth,
    decimal PendingThisMonth,
    GoalProjectionResponse Projection,
    IReadOnlyList<GoalSeriesPointResponse> Series,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
