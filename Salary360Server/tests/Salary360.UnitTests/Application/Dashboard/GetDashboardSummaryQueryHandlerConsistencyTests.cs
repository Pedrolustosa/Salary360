using NSubstitute;
using Salary360.Application.Allocations.Dtos;
using Salary360.Application.Allocations.Interfaces;
using Salary360.Application.Common;
using Salary360.Application.Dashboard;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Dashboard.Queries;
using Salary360.Application.Expenses.Dtos;
using Salary360.Application.Expenses.Interfaces;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Investments.Dtos;
using Salary360.Application.Investments.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Dashboard;

public sealed class GetDashboardSummaryQueryHandlerConsistencyTests
{
    private readonly Guid userId = Guid.NewGuid();
    private readonly ISalaryRecordRepository salaryRepository = Substitute.For<ISalaryRecordRepository>();
    private readonly IExpenseMonthTotalsReader expenseReader = Substitute.For<IExpenseMonthTotalsReader>();
    private readonly IAllocationCompetenceReader allocationReader = Substitute.For<IAllocationCompetenceReader>();
    private readonly IContractedFinancingSnapshotReader financingReader = Substitute.For<IContractedFinancingSnapshotReader>();
    private readonly IPortfolioOverviewReader portfolioReader = Substitute.For<IPortfolioOverviewReader>();
    private readonly ICurrentUser currentUser = Substitute.For<ICurrentUser>();
    private readonly ICurrentUserPermissions permissions = Substitute.For<ICurrentUserPermissions>();

    public GetDashboardSummaryQueryHandlerConsistencyTests()
    {
        currentUser.GetUserId().Returns(userId);
        permissions.HasPermission(Arg.Any<string>()).Returns(true);
    }

    [Fact]
    public async Task HandleAsync_TotalsMatchReadersAndComposition()
    {
        const int year = 2024;
        const int month = 6;
        var salary = new SalaryRecord(userId, year, month, 4000m, null,
            [("VR", SalaryItemType.Benefit, 200m), ("INSS", SalaryItemType.Deduction, 600m)], DateTime.UtcNow);
        salaryRepository.GetByCompetenceAsync(userId, year, month, Arg.Any<CancellationToken>()).Returns(salary);

        var expenseSummary = new ExpenseMonthSummaryDto(
            1500m, 800m, 2300m, 1500m, 800m, 4, [],
            true, 3600m, Money.Round(2300m / 3600m * 100m), Money.Round(3600m - 2300m));
        expenseReader.GetMonthSummaryAsync(userId, year, month, Arg.Any<CancellationToken>()).Returns(expenseSummary);

        var allocation = new SalaryAllocationDto(
            Guid.NewGuid(), year, month, 300m, 500m, 800m,
            [new AllocationLineDto(Guid.NewGuid(), "Reserve", AllocationLineType.Reserve, 300m, 0, null, null, null, null)],
            DateTime.UtcNow, DateTime.UtcNow);
        allocationReader.GetByCompetenceAsync(userId, year, month, Arg.Any<CancellationToken>()).Returns(allocation);

        portfolioReader.GetAsync(userId, Arg.Any<CancellationToken>()).Returns(new PortfolioOverviewDto(
            2, 1000m, 1200m, 200m, 20m, false, [], [], [], 0m, 0m, null, false, []));

        financingReader.GetAsync(userId, year, month, Arg.Any<CancellationToken>()).Returns(new ContractedFinancingSnapshotDto(
            50000m, 900m, 25m, 3600m, 1, []));

        var handler = new GetDashboardSummaryQueryHandler(
            salaryRepository, expenseReader, allocationReader, financingReader, portfolioReader, currentUser, permissions);

        var result = await handler.HandleAsync(new GetDashboardSummaryQuery(year, month));

        var planned = DashboardMonthComposition.PlannedSavings(allocation.TotalAllocated);
        var free = DashboardMonthComposition.FreeAmount(salary.NetAmount, expenseSummary.Total, planned, true);
        var situation = DashboardMonthComposition.Situation(free);

        Assert.True(result.HasSalary);
        Assert.Equal(salary.NetAmount, result.NetAmount);
        Assert.Equal(expenseSummary.Total, result.ExpensesTotal);
        Assert.Equal(expenseSummary.CommittedPercent, result.CommittedPercent);
        Assert.Equal(planned, result.PlannedSavings);
        Assert.Equal(free, result.FreeAmount);
        Assert.Equal(situation, result.AllocationSituation);
        Assert.True(result.HasAllocation);
        Assert.Equal(1200m, result.InvestedCurrentValue);
        Assert.Equal(200m, result.PortfolioResult);
        Assert.Equal(50000m, result.OutstandingBalance);
        Assert.Equal(900m, result.MonthInstallmentsTotal);
    }
}