using Salary360.Application.Allocations.Interfaces;
using Salary360.Application.Common;
using Salary360.Application.Dashboard;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Expenses.Interfaces;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Investments.Interfaces;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardSummaryQueryHandler(
    ISalaryRecordRepository salaryRepository,
    IExpenseMonthTotalsReader expenseReader,
    IAllocationCompetenceReader allocationReader,
    IContractedFinancingSnapshotReader financingReader,
    IPortfolioOverviewReader portfolioReader,
    ICurrentUser currentUser,
    ICurrentUserPermissions permissions) : IQueryHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
{
    public async Task<DashboardSummaryDto> HandleAsync(
        GetDashboardSummaryQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var salary = await salaryRepository.GetByCompetenceAsync(userId, request.Year, request.Month, cancellationToken);
        var hasSalary = salary is not null;
        decimal? net = salary?.NetAmount;

        decimal? expensesTotal = null;
        decimal? committedPercent = null;
        if (permissions.HasPermission(AppPermissions.Expenses.View))
        {
            var expenses = await expenseReader.GetMonthSummaryAsync(userId, request.Year, request.Month, cancellationToken);
            expensesTotal = expenses.Total;
            if (hasSalary && net is > 0m)
                committedPercent = expenses.CommittedPercent;
        }

        decimal? plannedSavings = null;
        var hasAllocation = false;
        AllocationSituation? situation = null;
        decimal? freeAmount = null;
        if (permissions.HasPermission(AppPermissions.Allocations.View))
        {
            var allocation = await allocationReader.GetByCompetenceAsync(userId, request.Year, request.Month, cancellationToken);
            hasAllocation = allocation is not null;
            plannedSavings = DashboardMonthComposition.PlannedSavings(allocation?.TotalAllocated ?? 0m);
            if (hasSalary && net is not null && expensesTotal is not null)
            {
                freeAmount = DashboardMonthComposition.FreeAmount(net.Value, expensesTotal.Value, plannedSavings.Value, true);
                situation = DashboardMonthComposition.Situation(freeAmount);
            }
        }

        decimal? investedCurrentValue = null;
        decimal? portfolioResult = null;
        if (permissions.HasPermission(AppPermissions.Investments.View))
        {
            var portfolio = await portfolioReader.GetAsync(userId, cancellationToken);
            investedCurrentValue = portfolio.TotalCurrentValue;
            portfolioResult = portfolio.TotalResult;
        }

        decimal? outstandingBalance = null;
        decimal? monthInstallments = null;
        if (permissions.HasPermission(AppPermissions.Financing.View))
        {
            var financing = await financingReader.GetAsync(userId, request.Year, request.Month, cancellationToken);
            outstandingBalance = financing.TotalOutstandingBalance;
            monthInstallments = financing.NextInstallmentsTotal;
        }

        return new DashboardSummaryDto(
            request.Year,
            request.Month,
            hasSalary,
            net,
            expensesTotal,
            committedPercent,
            plannedSavings,
            freeAmount,
            situation,
            hasAllocation,
            investedCurrentValue,
            portfolioResult,
            outstandingBalance,
            monthInstallments);
    }
}