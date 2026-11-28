namespace Salary360.Application.Goals.Dtos;

public sealed record PagedGoalContributionsDto(
    IReadOnlyList<GoalContributionDto> Items,
    int Page,
    int PageSize,
    int TotalCount);
