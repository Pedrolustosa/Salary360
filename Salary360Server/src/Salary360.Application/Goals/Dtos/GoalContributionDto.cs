using Salary360.Domain.Enums;

namespace Salary360.Application.Goals.Dtos;

public sealed record GoalContributionDto(
    Guid Id,
    ContributionKind Kind,
    decimal Amount,
    int Year,
    int Month,
    string? Note,
    DateTime CreatedAtUtc);
