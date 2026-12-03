using Salary360.Application.Common;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
namespace Salary360.Application.Dashboard.Attention.Providers;

public sealed class ExpenseDueSoonAttentionProvider(IExpenseRepository expenseRepository) : IAttentionProvider
{
    public int GetOrder() => 35;

    public string GetRequiredPermission() => AppPermissions.Expenses.View;

    public async Task<IReadOnlyList<AttentionItemDto>> GetAsync(
        AttentionContext context, CancellationToken cancellationToken = default)
    {
        var leadDays = context.DueReminderLeadDays ?? 3;
        var today = context.TimeProvider.GetUtcNow().UtcDateTime.Day;
        var lastDay = DateTime.DaysInMonth(context.Year, context.Month);
        var windowEnd = Math.Min(today + leadDays, lastDay);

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

        var items = new List<AttentionItemDto>();
        foreach (var expense in pageItems)
        {
            var dueDay = Expense.ResolveDueDay(expense.Year, expense.Month, expense.DueDay);
            if (dueDay <= 0 || dueDay < today || dueDay > windowEnd)
                continue;

            const string code = "expense_due_soon";
            items.Add(new AttentionItemDto(
                code,
                AttentionSeverity.Info,
                GetOrder(),
                new Dictionary<string, object>
                {
                    ["id"] = expense.Id,
                    ["name"] = expense.Name,
                    ["dueDay"] = dueDay,
                    ["amount"] = expense.Amount
                },
                $"{code}:{expense.Id}",
                AlertCategory.Expenses,
                "expenses",
                null));
        }

        return items;
    }
}