using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Profile;

public sealed record AdherenceResponse(
    IndicatorState State,
    IReadOnlyList<GroupAdherenceResponse> Groups,
    IReadOnlyList<Guid> UnclassifiedCategoryIds);
