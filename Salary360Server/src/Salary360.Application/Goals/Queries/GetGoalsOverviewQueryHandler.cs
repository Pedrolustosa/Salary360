using Salary360.Application.Goals.Dtos;
using Salary360.Application.Goals.Enums;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Common;

namespace Salary360.Application.Goals.Queries;

public sealed class GetGoalsOverviewQueryHandler(
    IGoalRepository goalRepository,
    ISalaryAllocationRepository allocationRepository,
    ISalaryRecordRepository salaryRepository,
    ICurrentUser currentUser,
    TimeProvider time,
    GoalMetricsBuilder metricsBuilder) : IQueryHandler<GetGoalsOverviewQuery, GoalsOverviewDto>
{
    public async Task<GoalsOverviewDto> HandleAsync(
        GetGoalsOverviewQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var goals = await goalRepository.ListActiveForOverviewAsync(userId, cancellationToken);
        var (year, month) = GoalCompetence.Current(time);
        var plannedByGoal = await allocationRepository.SumPlannedForGoalsInMonthAsync(
            userId, goals.Select(goal => goal.Id), year, month, cancellationToken);

        var items = goals
            .Select(goal => metricsBuilder.ToListItem(
                goal, year, month, plannedByGoal.GetValueOrDefault(goal.Id)))
            .ToList();

        var totalTarget = Money.Round(items.Sum(item => item.TargetAmount));
        var totalSaved = Money.Round(items.Sum(item => item.SavedAmount));
        var overallProgress = totalTarget <= 0 ? 0m : totalSaved / totalTarget;
        var requiredMonthly = Money.Round(items.Sum(item => item.RequiredPerMonth));
        var plannedTotal = Money.Round(items.Sum(item => item.PlannedThisMonth));

        var paceCounts = Enum.GetValues<GoalPace>()
            .ToDictionary(pace => pace, pace => items.Count(item => item.Pace == pace));

        var salary = await salaryRepository.GetByCompetenceAsync(userId, year, month, cancellationToken);
        decimal? net = salary?.NetAmount;
        decimal? percent = null;
        if (net is > 0)
            percent = Money.Round(requiredMonthly / net.Value * 100m);

        return new GoalsOverviewDto(
            totalTarget,
            totalSaved,
            overallProgress,
            requiredMonthly,
            plannedTotal,
            paceCounts,
            net,
            percent);
    }
}
