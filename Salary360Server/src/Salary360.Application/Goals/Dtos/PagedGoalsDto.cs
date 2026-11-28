namespace Salary360.Application.Goals.Dtos;

public sealed record PagedGoalsDto(
    IReadOnlyList<GoalListItemDto> Items,
    int Page,
    int PageSize,
    int TotalCount);
