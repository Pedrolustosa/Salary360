using NSubstitute;
using Salary360.Application.Allocations.Interfaces;
using Salary360.Application.Common;
using Salary360.Application.Dashboard.Queries;
using Salary360.Application.Expenses.Dtos;
using Salary360.Application.Expenses.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;

namespace Salary360.UnitTests.Application.Dashboard;

public sealed class GetDashboardCashFlowQueryHandlerTests
{
    private readonly ISalaryRecordRepository salaryRepository = Substitute.For<ISalaryRecordRepository>();
    private readonly IExpenseMonthTotalsReader expenseReader = Substitute.For<IExpenseMonthTotalsReader>();
    private readonly IAllocationCompetenceReader allocationReader = Substitute.For<IAllocationCompetenceReader>();
    private readonly ICurrentUser currentUser = Substitute.For<ICurrentUser>();
    private readonly ICurrentUserPermissions permissions = Substitute.For<ICurrentUserPermissions>();

    public GetDashboardCashFlowQueryHandlerTests()
    {
        permissions.HasPermission(AppPermissions.Expenses.View).Returns(true);
        permissions.HasPermission(AppPermissions.Allocations.View).Returns(true);
    }

    [Fact]
    public async Task HandleAsync_MonthWithoutSalary_HasNullFreeAmount()
    {
        var userId = Guid.NewGuid();
        currentUser.GetUserId().Returns(userId);
        salaryRepository.ListByPeriodAsync(userId, 2024, 2, 2024, 2, Arg.Any<CancellationToken>())
            .Returns([]);
        expenseReader.GetSeriesAsync(userId, 2024, 2, 2024, 2, Arg.Any<CancellationToken>())
            .Returns([new ExpenseSeriesPointDto(2024, 2, 100m, 50m)]);
        allocationReader.SumAllocatedByMonthAsync(userId, 2024, 2, 2024, 2, Arg.Any<CancellationToken>())
            .Returns([(2024, 2, 80m)]);

        var handler = CreateHandler();

        var point = Assert.Single((await handler.HandleAsync(new GetDashboardCashFlowQuery(2024, 2, 1))).Points);

        Assert.Null(point.NetAmount);
        Assert.Null(point.FreeAmount);
    }

    [Fact]
    public async Task HandleAsync_YearRollover_DecToJan()
    {
        var userId = Guid.NewGuid();
        currentUser.GetUserId().Returns(userId);
        salaryRepository.ListByPeriodAsync(userId, 2023, 11, 2024, 1, Arg.Any<CancellationToken>())
            .Returns([
                new SalaryRecord(userId, 2023, 11, 3000m, null, [], DateTime.UtcNow),
                new SalaryRecord(userId, 2023, 12, 3100m, null, [], DateTime.UtcNow),
                new SalaryRecord(userId, 2024, 1, 3200m, null, [], DateTime.UtcNow)
            ]);
        expenseReader.GetSeriesAsync(userId, 2023, 11, 2024, 1, Arg.Any<CancellationToken>())
            .Returns([
                new ExpenseSeriesPointDto(2023, 11, 500m, 200m),
                new ExpenseSeriesPointDto(2023, 12, 600m, 100m),
                new ExpenseSeriesPointDto(2024, 1, 400m, 150m)
            ]);
        allocationReader.SumAllocatedByMonthAsync(userId, 2023, 11, 2024, 1, Arg.Any<CancellationToken>())
            .Returns([(2023, 11, 100m), (2023, 12, 200m), (2024, 1, 300m)]);

        var handler = CreateHandler();

        var points = (await handler.HandleAsync(new GetDashboardCashFlowQuery(2024, 1, 3))).Points;

        Assert.Equal(3, points.Count);
        Assert.Equal((2023, 11), (points[0].Year, points[0].Month));
        Assert.Equal((2023, 12), (points[1].Year, points[1].Month));
        Assert.Equal((2024, 1), (points[2].Year, points[2].Month));
        Assert.Equal(Money.Round(3200m - 550m - 300m), points[2].FreeAmount);
    }

    [Fact]
    public async Task HandleAsync_WithoutExpensesPermission_DoesNotLoadExpenseSeries()
    {
        var userId = Guid.NewGuid();
        currentUser.GetUserId().Returns(userId);
        permissions.HasPermission(AppPermissions.Expenses.View).Returns(false);
        salaryRepository.ListByPeriodAsync(userId, 2024, 2, 2024, 2, Arg.Any<CancellationToken>())
            .Returns([new SalaryRecord(userId, 2024, 2, 4000m, null, [], DateTime.UtcNow)]);
        allocationReader.SumAllocatedByMonthAsync(userId, 2024, 2, 2024, 2, Arg.Any<CancellationToken>())
            .Returns([(2024, 2, 100m)]);

        var point = Assert.Single((await CreateHandler().HandleAsync(new GetDashboardCashFlowQuery(2024, 2, 1))).Points);

        Assert.Equal(4000m, point.NetAmount);
        Assert.Null(point.ExpensesTotal);
        Assert.Equal(100m, point.PlannedSavings);
        Assert.Null(point.FreeAmount);
        await expenseReader.DidNotReceiveWithAnyArgs().GetSeriesAsync(default, default, default, default, default);
    }

    private GetDashboardCashFlowQueryHandler CreateHandler()
        => new(salaryRepository, expenseReader, allocationReader, currentUser, permissions);
}