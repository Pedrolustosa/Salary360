using Salary360.Application.Expenses.Dtos;

namespace Salary360.Application.Expenses.Interfaces;

public interface IExpenseMonthTotalsReader
{
    Task<ExpenseMonthSummaryDto> GetMonthSummaryAsync(
        Guid userId, int year, int month, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExpenseSeriesPointDto>> GetSeriesAsync(
        Guid userId, int fromYear, int fromMonth, int toYear, int toMonth, CancellationToken cancellationToken = default);
}