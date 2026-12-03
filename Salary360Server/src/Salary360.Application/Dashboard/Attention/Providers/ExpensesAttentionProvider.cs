using Salary360.Application.Common;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Expenses.Interfaces;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Dashboard.Attention.Providers;

public sealed class ExpensesAttentionProvider(
    IExpenseRepository expenseRepository,
    IExpenseMonthTotalsReader expenseReader) : IAttentionProvider
{
    public int GetOrder() => 30;

    public string GetRequiredPermission() => AppPermissions.Expenses.View;

    public async Task<IReadOnlyList<AttentionItemDto>> GetAsync(
        AttentionContext context, CancellationToken cancellationToken = default)
    {
        var items = new List<AttentionItemDto>();
        var today = context.TimeProvider.GetUtcNow().UtcDateTime.Day;
        var (pageItems, _) = await expenseRepository.ListAsync(
            context.UserId,
            context.Year,
            context.Month,
            null,
            null,
            false,
            1,
            Expense.MaxPerUserPerMonth,
            cancellationToken);

        var overdue = pageItems
            .Where(expense =>
            {
                var dueDay = Expense.ResolveDueDay(expense.Year, expense.Month, expense.DueDay);
                return dueDay > 0 && today > dueDay;
            })
            .ToList();

        if (overdue.Count > 0)
        {
            const string code = "expenses_overdue";
            var total = Money.Round(overdue.Sum(expense => expense.Amount));
            items.Add(new AttentionItemDto(
                code,
                AttentionSeverity.Warning,
                GetOrder(),
                new Dictionary<string, object> { ["count"] = overdue.Count, ["total"] = total },
                $"{code}:{context.Year}-{context.Month:D2}",
                AlertCategory.Expenses,
                "expenses",
                null));
        }

        var summary = await expenseReader.GetMonthSummaryAsync(
            context.UserId, context.Year, context.Month, cancellationToken);
        if (summary.HasSalary && summary.NetAmount is > 0m && summary.Total > summary.NetAmount)
        {
            const string code = "expenses_above_net";
            items.Add(new AttentionItemDto(
                code,
                AttentionSeverity.Critical,
                GetOrder(),
                new Dictionary<string, object>
                {
                    ["total"] = summary.Total,
                    ["net"] = summary.NetAmount!.Value
                },
                $"{code}:{context.Year}-{context.Month:D2}",
                AlertCategory.Expenses,
                "expenses",
                null));
        }

        return items;
    }
}