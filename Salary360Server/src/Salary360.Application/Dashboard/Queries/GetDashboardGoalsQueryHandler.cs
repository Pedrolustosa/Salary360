using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Goals;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardGoalsQueryHandler(
    IGoalRepository goalRepository,
    ISalaryAllocationRepository allocationRepository,
    ICurrentUser currentUser,
    TimeProvider time,
    GoalMetricsBuilder metricsBuilder) : IQueryHandler<GetDashboardGoalsQuery, DashboardGoalsDto>
{
    public async Task<DashboardGoalsDto> HandleAsync(
        GetDashboardGoalsQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var (items, _) = await goalRepository.ListAsync(userId, false, false, null, 1, 100, cancellationToken);
        var ordered = items
            .OrderBy(goal => goal.DeadlineYear)
            .ThenBy(goal => goal.DeadlineMonth)
            .Take(request.Limit)
            .ToList();

        var (year, month) = GoalCompetence.Current(time);
        var plannedByGoal = await allocationRepository.SumPlannedForGoalsInMonthAsync(
            userId, ordered.Select(goal => goal.Id), year, month, cancellationToken);

        var dtos = ordered
            .Select(goal =>
            {
                var metrics = metricsBuilder.ToListItem(
                    goal, year, month, plannedByGoal.GetValueOrDefault(goal.Id));
                return new DashboardGoalItemDto(
                    metrics.Id,
                    metrics.Name,
                    metrics.SavedAmount,
                    metrics.TargetAmount,
                    metrics.Progress,
                    metrics.DeadlineYear,
                    metrics.DeadlineMonth,
                    metrics.Pace,
                    metrics.RequiredPerMonth,
                    metrics.ColorKey,
                    metrics.IconKey,
                    metrics.IsCompleted,
                    metrics.PlannedThisMonth,
                    metrics.ContributedThisMonth,
                    metrics.PendingThisMonth);
            })
            .ToList();

        return new DashboardGoalsDto(dtos);
    }
}