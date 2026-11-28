using Salary360.Application.Goals.Dtos;
using Salary360.Application.Goals.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Application.Goals.Services;

public sealed class GoalProjectionCalculator : IGoalProjectionCalculator
{
    public GoalProjectionDto Calculate(
        decimal savedAmount,
        decimal targetAmount,
        int currentYear,
        int currentMonth,
        IReadOnlyList<(int Year, int Month, ContributionKind Kind, decimal Amount)> contributions)
    {
        if (savedAmount >= targetAmount)
            return new GoalProjectionDto(false, null, null, null);

        var monthlyNets = contributions
            .GroupBy(item => (item.Year, item.Month))
            .Select(group =>
            {
                var deposits = group.Where(item => item.Kind == ContributionKind.Deposit).Sum(item => item.Amount);
                var withdrawals = group.Where(item => item.Kind == ContributionKind.Withdrawal).Sum(item => item.Amount);
                return new
                {
                    group.Key.Year,
                    group.Key.Month,
                    Net = Money.Round(deposits - withdrawals)
                };
            })
            .Where(item => item.Net != 0)
            .OrderByDescending(item => item.Year)
            .ThenByDescending(item => item.Month)
            .Take(3)
            .ToList();

        if (monthlyNets.Count == 0)
            return new GoalProjectionDto(false, null, null, null);

        var average = Money.Round(monthlyNets.Average(item => item.Net));
        if (average <= 0)
            return new GoalProjectionDto(false, average, null, null);

        var remaining = targetAmount - savedAmount;
        var monthsNeeded = (int)Math.Ceiling(remaining / average);
        if (monthsNeeded < 0)
            monthsNeeded = 0;

        var estimated = new DateOnly(currentYear, currentMonth, 1).AddMonths(monthsNeeded);
        return new GoalProjectionDto(true, average, estimated.Year, estimated.Month);
    }
}
