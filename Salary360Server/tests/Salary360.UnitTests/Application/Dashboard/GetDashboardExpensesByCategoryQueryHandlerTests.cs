using NSubstitute;
using Salary360.Application.Dashboard.Queries;
using Salary360.Application.Expenses.Dtos;
using Salary360.Application.Expenses.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Dashboard;

public sealed class GetDashboardExpensesByCategoryQueryHandlerTests
{
    private readonly IExpenseMonthTotalsReader expenseReader = Substitute.For<IExpenseMonthTotalsReader>();
    private readonly ICurrentUser currentUser = Substitute.For<ICurrentUser>();

    [Fact]
    public async Task HandleAsync_TopN_WithOtherRollup()
    {
        var userId = Guid.NewGuid();
        currentUser.GetUserId().Returns(userId);
        var categories = Enumerable.Range(1, 7)
            .Select(index => new ExpenseCategorySummaryDto(
                Guid.NewGuid(), $"Cat{index}", null, CategoryColor.Blue, CategoryIcon.Home,
                100m * (8 - index), Money.Round(100m * (8 - index) / 2800m * 100m)))
            .ToList();
        expenseReader.GetMonthSummaryAsync(userId, 2024, 6, Arg.Any<CancellationToken>())
            .Returns(new ExpenseMonthSummaryDto(0m, 0m, 2800m, 0m, 2800m, 7, categories, true, 5000m, 56m, 2200m));

        var handler = new GetDashboardExpensesByCategoryQueryHandler(expenseReader, currentUser);

        var slices = (await handler.HandleAsync(new GetDashboardExpensesByCategoryQuery(2024, 6, 5))).Slices;

        Assert.Equal(6, slices.Count);
        Assert.Equal(5, slices.Count(slice => !slice.IsOther));
        var other = Assert.Single(slices, slice => slice.IsOther);
        Assert.Equal("other", other.SystemKey);
        Assert.Equal(300m, other.Total);
        Assert.Equal(Money.Round(300m / 2800m * 100m), other.PercentOfTotal);
    }
}