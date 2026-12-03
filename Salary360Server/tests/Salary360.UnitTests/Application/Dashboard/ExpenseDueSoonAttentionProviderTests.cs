using NSubstitute;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Attention.Providers;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Expenses.Dtos;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Dashboard;

public sealed class ExpenseDueSoonAttentionProviderTests
{
    private readonly IExpenseRepository expenses = Substitute.For<IExpenseRepository>();
    private readonly ExpenseDueSoonAttentionProvider provider;

    public ExpenseDueSoonAttentionProviderTests()
        => provider = new ExpenseDueSoonAttentionProvider(expenses);

    [Fact]
    public async Task GetAsync_IncludesDueDay31_WhenFebruaryClampFallsInsideLeadWindow()
    {
        var userId = Guid.NewGuid();
        var expenseId = Guid.NewGuid();
        var time = new FixedTimeProvider(new DateTimeOffset(2026, 2, 26, 12, 0, 0, TimeSpan.Zero));
        expenses.ListAsync(userId, 2026, 2, null, null, false, 1, Expense.MaxPerUserPerMonth, Arg.Any<CancellationToken>())
            .Returns(([ExpenseItem(expenseId, 31)], 1));

        var items = await provider.GetAsync(Context(userId, time, leadDays: 3));

        var item = Assert.Single(items);
        Assert.Equal($"expense_due_soon:{expenseId}", item.ReferenceKey);
        Assert.Equal(28, item.Params["dueDay"]);
    }

    [Fact]
    public async Task GetAsync_ExcludesDueDay31_WhenFebruaryClampIsOutsideLeadWindow()
    {
        var userId = Guid.NewGuid();
        var time = new FixedTimeProvider(new DateTimeOffset(2026, 2, 20, 12, 0, 0, TimeSpan.Zero));
        expenses.ListAsync(userId, 2026, 2, null, null, false, 1, Expense.MaxPerUserPerMonth, Arg.Any<CancellationToken>())
            .Returns(([ExpenseItem(Guid.NewGuid(), 31)], 1));

        var items = await provider.GetAsync(Context(userId, time, leadDays: 3));

        Assert.Empty(items);
    }

    private static AttentionContext Context(Guid userId, TimeProvider time, int leadDays)
        => new()
        {
            UserId = userId,
            Year = time.GetUtcNow().Year,
            Month = time.GetUtcNow().Month,
            TimeProvider = time,
            Purpose = AttentionPurpose.Alerts,
            DueReminderLeadDays = leadDays
        };

    private static ExpenseListItemDto ExpenseItem(Guid id, int dueDay)
        => new(
            id,
            Guid.NewGuid(),
            "Rent",
            null,
            CategoryColor.Blue,
            CategoryIcon.Home,
            "Rent",
            ExpenseType.Fixed,
            1200m,
            2026,
            2,
            dueDay,
            false,
            null,
            null);

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
