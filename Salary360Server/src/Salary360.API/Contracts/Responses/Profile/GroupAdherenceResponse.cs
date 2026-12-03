using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Profile;

public sealed record GroupAdherenceResponse(
    BudgetGroup Group,
    decimal TargetPercent,
    decimal? ActualPercent,
    decimal? DifferencePoints,
    TargetStatus? Status);
