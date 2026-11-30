using Salary360.Application.Expenses.Dtos;
using Salary360.Application.Expenses.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.Application.Expenses.Queries;

public sealed class GetExpenseMonthSummaryQueryHandler(
    IExpenseMonthTotalsReader reader,
    ICurrentUser currentUser) : IQueryHandler<GetExpenseMonthSummaryQuery, ExpenseMonthSummaryDto>
{
    public Task<ExpenseMonthSummaryDto> HandleAsync(
        GetExpenseMonthSummaryQuery request, CancellationToken cancellationToken = default)
        => reader.GetMonthSummaryAsync(currentUser.GetUserId(), request.Year, request.Month, cancellationToken);
}