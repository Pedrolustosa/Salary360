using Salary360.Domain.Entities;

namespace Salary360.Application.Alerts;

public sealed record AlertEvaluationResult(
    int Created,
    int Updated,
    int Resolved,
    IReadOnlyList<UserAlert> ToNotify);