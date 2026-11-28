using Salary360.Application.Goals.Interfaces;
using Salary360.Domain.Common;

namespace Salary360.Application.Goals.Services;

public sealed class GoalProgressCalculator : IGoalProgressCalculator
{
    public decimal CalculateSaved(decimal initialAmount, decimal deposits, decimal withdrawals)
        => Money.Round(initialAmount + deposits - withdrawals);

    public decimal CalculateProgress(decimal savedAmount, decimal targetAmount)
        => targetAmount <= 0 ? 0m : savedAmount / targetAmount;

    public decimal CalculateRemaining(decimal savedAmount, decimal targetAmount)
    {
        var remaining = targetAmount - savedAmount;
        return remaining <= 0 ? 0m : Money.Round(remaining);
    }

    public int CalculateMonthsRemaining(int currentYear, int currentMonth, int deadlineYear, int deadlineMonth)
    {
        var months = (deadlineYear - currentYear) * 12 + (deadlineMonth - currentMonth) + 1;
        return months < 1 ? 1 : months;
    }

    public decimal CalculateRequiredPerMonth(decimal targetAmount, decimal savedAmount, int monthsRemaining)
    {
        var remaining = targetAmount - savedAmount;
        if (remaining <= 0 || monthsRemaining <= 0)
            return 0m;

        return Money.Round(remaining / monthsRemaining);
    }
}
