using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Profile;

public sealed record LevelIndicatorResponse(
    IndicatorState State,
    decimal? Actual,
    decimal? Target,
    TargetStatus? Status);
