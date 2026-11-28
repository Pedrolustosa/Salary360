using Salary360.Application.Goals.Enums;

namespace Salary360.API.Contracts.Responses.Financing;

public sealed record DownPaymentFundingResponse(
    Guid? GoalId,
    string? GoalName,
    decimal DownPayment,
    decimal SavedAmount,
    decimal Gap,
    bool HasGoal,
    GoalPace? Pace,
    bool PaceCoversDeadline);
