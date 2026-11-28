namespace Salary360.Application.Goals.Interfaces;

public interface IGoalProgressCalculator
{
    decimal CalculateSaved(decimal initialAmount, decimal deposits, decimal withdrawals);

    decimal CalculateProgress(decimal savedAmount, decimal targetAmount);

    decimal CalculateRemaining(decimal savedAmount, decimal targetAmount);

    int CalculateMonthsRemaining(int currentYear, int currentMonth, int deadlineYear, int deadlineMonth);

    decimal CalculateRequiredPerMonth(decimal targetAmount, decimal savedAmount, int monthsRemaining);
}
