using NSubstitute;
using Salary360.Application.Common;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Dashboard.Queries;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Expenses.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Dashboard;

public sealed class GetDashboardUpcomingQueryHandlerTests
{
    private readonly IExpenseRepository expenseRepository = Substitute.For<IExpenseRepository>();
    private readonly IContractedFinancingSnapshotReader financingReader = Substitute.For<IContractedFinancingSnapshotReader>();
    private readonly ICurrentUser currentUser = Substitute.For<ICurrentUser>();
    private readonly ICurrentUserPermissions permissions = Substitute.For<ICurrentUserPermissions>();

    public GetDashboardUpcomingQueryHandlerTests()
    {
        permissions.HasPermission(AppPermissions.Financing.View).Returns(true);
    }

    [Fact]
    public async Task HandleAsync_FebruaryDueDay31_IsClamped()
    {
        var userId = Guid.NewGuid();
        currentUser.GetUserId().Returns(userId);
        var time = new FixedTimeProvider(new DateTimeOffset(2024, 2, 1, 0, 0, 0, TimeSpan.Zero));
        expenseRepository.ListAsync(userId, 2024, 2, null, null, false, 1, Expense.MaxPerUserPerMonth, Arg.Any<CancellationToken>())
            .Returns((new List<ExpenseListItemDto>
            {
                new(Guid.NewGuid(), Guid.NewGuid(), "Bills", null, CategoryColor.Blue, CategoryIcon.Home,
                    "End of month", ExpenseType.Fixed, 80m, 2024, 2, 31, false, null, null)
            }, 1));
        financingReader.GetAsync(userId, 2024, 2, Arg.Any<CancellationToken>())
            .Returns(new ContractedFinancingSnapshotDto(0m, 0m, null, null, 0, []));

        var handler = new GetDashboardUpcomingQueryHandler(
            expenseRepository, financingReader, currentUser, permissions, time);

        var result = await handler.HandleAsync(new GetDashboardUpcomingQuery(31));

        var item = Assert.Single(result.Items, i => i.Kind == UpcomingItemKind.Expense);
        Assert.Equal(29, item.DueDay);
    }

    [Fact]
    public async Task HandleAsync_SeparatesOverdueAndUpcoming()
    {
        var userId = Guid.NewGuid();
        currentUser.GetUserId().Returns(userId);
        var time = new FixedTimeProvider(new DateTimeOffset(2024, 6, 20, 0, 0, 0, TimeSpan.Zero));
        expenseRepository.ListAsync(userId, 2024, 6, null, null, false, 1, Expense.MaxPerUserPerMonth, Arg.Any<CancellationToken>())
            .Returns((new List<ExpenseListItemDto>
            {
                new(Guid.NewGuid(), Guid.NewGuid(), "A", null, CategoryColor.Blue, CategoryIcon.Home,
                    "Late", ExpenseType.Fixed, 10m, 2024, 6, 5, false, null, null),
                new(Guid.NewGuid(), Guid.NewGuid(), "B", null, CategoryColor.Blue, CategoryIcon.Home,
                    "Soon", ExpenseType.Fixed, 20m, 2024, 6, 25, false, null, null)
            }, 2));
        financingReader.GetAsync(userId, 2024, 6, Arg.Any<CancellationToken>())
            .Returns(new ContractedFinancingSnapshotDto(0m, 0m, null, null, 0, []));

        var handler = new GetDashboardUpcomingQueryHandler(
            expenseRepository, financingReader, currentUser, permissions, time);

        var result = await handler.HandleAsync(new GetDashboardUpcomingQuery(15));

        Assert.Equal(2, result.Items.Count);
        Assert.True(result.Items[0].IsOverdue);
        Assert.False(result.Items[1].IsOverdue);
    }

    [Fact]
    public async Task HandleAsync_FinancingInstallment_HasNullDueDay()
    {
        var userId = Guid.NewGuid();
        currentUser.GetUserId().Returns(userId);
        var time = new FixedTimeProvider(new DateTimeOffset(2024, 6, 10, 0, 0, 0, TimeSpan.Zero));
        expenseRepository.ListAsync(userId, 2024, 6, null, null, false, 1, Expense.MaxPerUserPerMonth, Arg.Any<CancellationToken>())
            .Returns((Array.Empty<ExpenseListItemDto>(), 0));
        var planId = Guid.NewGuid();
        financingReader.GetAsync(userId, 2024, 6, Arg.Any<CancellationToken>())
            .Returns(new ContractedFinancingSnapshotDto(
                5000m, 300m, null, null, 1,
                [new ContractedFinancingPlanSnapshotItemDto(planId, "Car", 5000m, 300m, null, null, null, null, null)]));

        var handler = new GetDashboardUpcomingQueryHandler(
            expenseRepository, financingReader, currentUser, permissions, time);

        var item = Assert.Single((await handler.HandleAsync(new GetDashboardUpcomingQuery(15))).Items);

        Assert.Equal(UpcomingItemKind.FinancingInstallment, item.Kind);
        Assert.Null(item.DueDay);
        Assert.Equal(planId, item.FinancingPlanId);
    }

    [Fact]
    public async Task HandleAsync_LimitsToTenItems()
    {
        var userId = Guid.NewGuid();
        currentUser.GetUserId().Returns(userId);
        var time = new FixedTimeProvider(new DateTimeOffset(2024, 6, 1, 0, 0, 0, TimeSpan.Zero));
        var expenses = Enumerable.Range(1, 12)
            .Select(index => new ExpenseListItemDto(
                Guid.NewGuid(), Guid.NewGuid(), "C", null, CategoryColor.Blue, CategoryIcon.Home,
                $"E{index}", ExpenseType.Variable, 10m, 2024, 6, index + 1, false, null, null))
            .ToList();
        expenseRepository.ListAsync(userId, 2024, 6, null, null, false, 1, Expense.MaxPerUserPerMonth, Arg.Any<CancellationToken>())
            .Returns((expenses, 12));
        financingReader.GetAsync(userId, 2024, 6, Arg.Any<CancellationToken>())
            .Returns(new ContractedFinancingSnapshotDto(0m, 0m, null, null, 0, []));

        var handler = new GetDashboardUpcomingQueryHandler(
            expenseRepository, financingReader, currentUser, permissions, time);

        Assert.Equal(10, (await handler.HandleAsync(new GetDashboardUpcomingQuery(30))).Items.Count);
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}