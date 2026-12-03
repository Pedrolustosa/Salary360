using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Dtos;

public sealed record LevelIndicatorDto(
    IndicatorState State,
    decimal? Actual,
    decimal? Target,
    TargetStatus? Status);
