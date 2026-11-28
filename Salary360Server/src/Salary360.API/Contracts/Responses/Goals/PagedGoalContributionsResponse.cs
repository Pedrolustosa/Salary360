namespace Salary360.API.Contracts.Responses.Goals;

public sealed record PagedGoalContributionsResponse(
    IReadOnlyList<GoalContributionResponse> Items,
    int Page,
    int PageSize,
    int TotalCount);
