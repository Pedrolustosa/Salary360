using NSubstitute;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Attention.Providers;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Expenses.Dtos;
using Salary360.Application.Expenses.Interfaces;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Dashboard;

public sealed class ExpensesAttentionProviderTests
{
    private readonly IExpenseRepository expenseRepository = Substitute.For<IExpenseRepository>();
    private readonly IExpenseMonthTotalsReader expenseReader = Substitute.For<IExpenseMonthTotalsReader>();
    private readonly ExpensesAttentionProvider provider;

    public ExpensesAttentionProviderTests()
        => provider = new ExpensesAttentionProvider(expenseRepository, expenseReader);

    [Fact]
    public async Task GetAsync_OverdueExpenses_ReturnsWarning()
    {
        var userId = Guid.NewGuid();
        var time = new FixedTimeProvider(new DateTimeOffset(2024, 6, 20, 0, 0, 0, TimeSpan.Zero));
        expenseRepository.ListAsync(userId, 2024, 6, null, null, false, 1, Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns((new List<ExpenseListItemDto>
            {
                new(Guid.NewGuid(), Guid.NewGuid(), "Housing", null, CategoryColor.Blue, CategoryIcon.Home,
                    "Rent", ExpenseType.Fixed, 100m, 2024, 6, 5, false, null, null)
            }, 1));
        expenseReader.GetMonthSummaryAsync(userId, 2024, 6, Arg.Any<CancellationToken>()).Returns(
            new ExpenseMonthSummaryDto(100m, 0m, 100m, 0m, 100m, 1, [], true, 5000m, 2m, 4900m));

        var items = await provider.GetAsync(new AttentionContext
        {
            UserId = userId,
            Year = 2024,
            Month = 6,
            TimeProvider = time
        });

        Assert.Contains(items, item => item.Code == "expenses_overdue" && item.Severity == AttentionSeverity.Warning);
    }

    [Fact]
    public async Task GetAsync_AboveNet_ReturnsCritical()
    {
        var userId = Guid.NewGuid();
        var time = new FixedTimeProvider(new DateTimeOffset(2024, 6, 5, 0, 0, 0, TimeSpan.Zero));
        expenseRepository.ListAsync(userId, 2024, 6, null, null, false, 1, Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns((Array.Empty<ExpenseListItemDto>(), 0));
        expenseReader.GetMonthSummaryAsync(userId, 2024, 6, Arg.Any<CancellationToken>()).Returns(
            new ExpenseMonthSummaryDto(3000m, 1000m, 4000m, 0m, 4000m, 2, [], true, 3500m, 114.29m, -500m));

        var items = await provider.GetAsync(new AttentionContext
        {
            UserId = userId,
            Year = 2024,
            Month = 6,
            TimeProvider = time
        });

        var item = Assert.Single(items);
        Assert.Equal("expenses_above_net", item.Code);
        Assert.Equal(AttentionSeverity.Critical, item.Severity);
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}