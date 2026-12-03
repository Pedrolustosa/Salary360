using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Dtos;

public sealed record AdherenceDto(
    IndicatorState State,
    IReadOnlyList<GroupAdherenceDto> Groups,
    IReadOnlyList<Guid> UnclassifiedCategoryIds);
