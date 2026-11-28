using Salary360.Application.Goals.Dtos;
using Salary360.Application.Goals.Enums;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;

namespace Salary360.Application.Goals.Queries;

public sealed class ListGoalsQueryHandler(
    IGoalRepository goalRepository,
    ISalaryAllocationRepository allocationRepository,
    ICurrentUser currentUser,
    TimeProvider time,
    GoalMetricsBuilder metricsBuilder) : IQueryHandler<ListGoalsQuery, PagedGoalsDto>
{
    public async Task<PagedGoalsDto> HandleAsync(
        ListGoalsQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        bool? archived = request.Status switch
        {
            GoalListStatus.Archived => true,
            GoalListStatus.Active or GoalListStatus.Completed => false,
            _ => false
        };
        bool? completed = request.Status switch
        {
            GoalListStatus.Completed => true,
            GoalListStatus.Active => false,
            _ => null
        };

        var (items, total) = await goalRepository.ListAsync(
            userId,
            archived,
            completed,
            request.Type,
            request.Page,
            request.PageSize,
            cancellationToken);

        var (year, month) = GoalCompetence.Current(time);
        var plannedByGoal = await allocationRepository.SumPlannedForGoalsInMonthAsync(
            userId, items.Select(goal => goal.Id), year, month, cancellationToken);

        var dtos = items
            .Select(goal => metricsBuilder.ToListItem(
                goal,
                year,
                month,
                plannedByGoal.GetValueOrDefault(goal.Id)))
            .ToList();

        return new PagedGoalsDto(dtos, request.Page, request.PageSize, total);
    }
}
