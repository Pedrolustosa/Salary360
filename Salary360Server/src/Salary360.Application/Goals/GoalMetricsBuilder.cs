using Salary360.Application.Goals.Dtos;
using Salary360.Application.Goals.Enums;
using Salary360.Application.Goals.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Goals;

public sealed class GoalMetricsBuilder(
    IGoalProgressCalculator progressCalculator,
    IGoalPaceEvaluator paceEvaluator,
    IGoalProjectionCalculator projectionCalculator)
{
    public GoalListItemDto ToListItem(
        Goal goal,
        int currentYear,
        int currentMonth,
        decimal plannedThisMonth)
    {
        var saved = goal.SavedAmount;
        var monthsRemaining = progressCalculator.CalculateMonthsRemaining(
            currentYear, currentMonth, goal.DeadlineYear, goal.DeadlineMonth);
        var required = progressCalculator.CalculateRequiredPerMonth(
            goal.TargetAmount, saved, monthsRemaining);
        var expected = paceEvaluator.CalculateExpectedSaved(
            goal.InitialAmount,
            goal.TargetAmount,
            goal.StartYear,
            goal.StartMonth,
            goal.DeadlineYear,
            goal.DeadlineMonth,
            currentYear,
            currentMonth);
        var pace = paceEvaluator.Evaluate(
            saved,
            goal.TargetAmount,
            expected,
            currentYear,
            currentMonth,
            goal.DeadlineYear,
            goal.DeadlineMonth);
        var contributed = Money.Round(
            goal.Contributions
                .Where(contribution => contribution.Year == currentYear && contribution.Month == currentMonth)
                .Sum(contribution => contribution.Kind == ContributionKind.Deposit
                    ? contribution.Amount
                    : -contribution.Amount));
        if (contributed < 0)
            contributed = 0m;

        var depositThisMonth = Money.Round(
            goal.Contributions
                .Where(contribution =>
                    contribution.Year == currentYear
                    && contribution.Month == currentMonth
                    && contribution.Kind == ContributionKind.Deposit)
                .Sum(contribution => contribution.Amount));

        var pending = plannedThisMonth - depositThisMonth;
        if (pending < 0)
            pending = 0m;

        return new GoalListItemDto(
            goal.Id,
            goal.Name,
            goal.Type,
            goal.TargetAmount,
            goal.InitialAmount,
            saved,
            progressCalculator.CalculateProgress(saved, goal.TargetAmount),
            progressCalculator.CalculateRemaining(saved, goal.TargetAmount),
            goal.StartYear,
            goal.StartMonth,
            goal.DeadlineYear,
            goal.DeadlineMonth,
            monthsRemaining,
            required,
            pace,
            goal.ColorKey,
            goal.IconKey,
            goal.IsArchived,
            goal.IsCompleted,
            Money.Round(plannedThisMonth),
            depositThisMonth,
            Money.Round(pending));
    }

    public GoalDetailDto ToDetail(
        Goal goal,
        int currentYear,
        int currentMonth,
        decimal plannedThisMonth)
    {
        var listItem = ToListItem(goal, currentYear, currentMonth, plannedThisMonth);
        var projection = projectionCalculator.Calculate(
            goal.SavedAmount,
            goal.TargetAmount,
            currentYear,
            currentMonth,
            goal.Contributions
                .Select(contribution => (contribution.Year, contribution.Month, contribution.Kind, contribution.Amount))
                .ToList());

        var series = BuildSeries(goal, currentYear, currentMonth);

        return new GoalDetailDto(
            listItem.Id,
            listItem.Name,
            listItem.Type,
            listItem.TargetAmount,
            listItem.InitialAmount,
            listItem.SavedAmount,
            listItem.Progress,
            listItem.RemainingAmount,
            listItem.StartYear,
            listItem.StartMonth,
            listItem.DeadlineYear,
            listItem.DeadlineMonth,
            listItem.MonthsRemaining,
            listItem.RequiredPerMonth,
            listItem.Pace,
            listItem.ColorKey,
            listItem.IconKey,
            goal.Notes,
            listItem.IsArchived,
            listItem.IsCompleted,
            listItem.PlannedThisMonth,
            listItem.ContributedThisMonth,
            listItem.PendingThisMonth,
            projection,
            series,
            goal.CreatedAtUtc,
            goal.UpdatedAtUtc);
    }

    private IReadOnlyList<GoalSeriesPointDto> BuildSeries(Goal goal, int currentYear, int currentMonth)
    {
        var endYear = goal.DeadlineYear;
        var endMonth = goal.DeadlineMonth;
        if (currentYear > endYear || (currentYear == endYear && currentMonth > endMonth))
        {
            endYear = currentYear;
            endMonth = currentMonth;
        }

        var points = new List<GoalSeriesPointDto>();
        var cursor = new DateOnly(goal.StartYear, goal.StartMonth, 1);
        var end = new DateOnly(endYear, endMonth, 1);
        var running = goal.InitialAmount;

        var byMonth = goal.Contributions
            .GroupBy(contribution => (contribution.Year, contribution.Month))
            .ToDictionary(
                group => group.Key,
                group => Money.Round(
                    group.Sum(contribution =>
                        contribution.Kind == ContributionKind.Deposit
                            ? contribution.Amount
                            : -contribution.Amount)));

        while (cursor <= end)
        {
            if (byMonth.TryGetValue((cursor.Year, cursor.Month), out var net))
                running = Money.Round(running + net);

            var expected = paceEvaluator.CalculateExpectedSaved(
                goal.InitialAmount,
                goal.TargetAmount,
                goal.StartYear,
                goal.StartMonth,
                goal.DeadlineYear,
                goal.DeadlineMonth,
                cursor.Year,
                cursor.Month);

            points.Add(new GoalSeriesPointDto(cursor.Year, cursor.Month, running, expected));
            cursor = cursor.AddMonths(1);
        }

        return points;
    }
}
