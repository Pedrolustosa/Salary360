namespace Salary360.API.Contracts.Responses.Goals;

public sealed record PagedGoalsResponse(
    IReadOnlyList<GoalListItemResponse> Items,
    int Page,
    int PageSize,
    int TotalCount);
