using Salary360.Application.Goals.Enums;

namespace Salary360.Application.Financing.Dtos;

public sealed record DownPaymentFundingDto(
    Guid? GoalId,
    string? GoalName,
    decimal DownPayment,
    decimal SavedAmount,
    decimal Gap,
    bool HasGoal,
    GoalPace? Pace,
    bool PaceCoversDeadline);
