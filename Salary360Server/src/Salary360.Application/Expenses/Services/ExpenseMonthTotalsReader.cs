using Salary360.Application.Expenses.Dtos;
using Salary360.Application.Expenses.Interfaces;
using Salary360.Application.Interfaces.Persistence;

namespace Salary360.Application.Expenses.Services;

public sealed class ExpenseMonthTotalsReader(IExpenseRepository repository) : IExpenseMonthTotalsReader
{
    public Task<ExpenseMonthSummaryDto> GetMonthSummaryAsync(
        Guid userId, int year, int month, CancellationToken cancellationToken = default)
        => repository.GetMonthSummaryAsync(userId, year, month, cancellationToken);

    public Task<IReadOnlyList<ExpenseSeriesPointDto>> GetSeriesAsync(
        Guid userId, int fromYear, int fromMonth, int toYear, int toMonth, CancellationToken cancellationToken = default)
        => repository.GetSeriesAsync(userId, fromYear, fromMonth, toYear, toMonth, cancellationToken);
}