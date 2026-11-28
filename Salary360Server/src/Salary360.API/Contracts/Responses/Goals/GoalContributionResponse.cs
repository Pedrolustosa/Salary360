using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Goals;

public sealed record GoalContributionResponse(
    Guid Id,
    ContributionKind Kind,
    decimal Amount,
    int Year,
    int Month,
    string? Note,
    DateTime CreatedAtUtc);
