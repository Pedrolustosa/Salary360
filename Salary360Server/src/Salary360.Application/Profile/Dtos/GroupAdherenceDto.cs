using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Dtos;

public sealed record GroupAdherenceDto(
    BudgetGroup Group,
    decimal TargetPercent,
    decimal? ActualPercent,
    decimal? DifferencePoints,
    TargetStatus? Status);
