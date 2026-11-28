using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Requests.Goals;

public sealed record UpdateGoalRequest(
    string Name,
    GoalType Type,
    decimal TargetAmount,
    decimal InitialAmount,
    int DeadlineYear,
    int DeadlineMonth,
    CategoryColor ColorKey,
    CategoryIcon IconKey,
    string? Notes);
