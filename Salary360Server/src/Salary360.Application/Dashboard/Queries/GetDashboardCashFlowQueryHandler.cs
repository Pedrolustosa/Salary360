using Salary360.Application.Allocations.Interfaces;
using Salary360.Application.Common;
using Salary360.Application.Dashboard;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Expenses.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using ApplicationCompetence = Salary360.Application.SalaryIntelligence.Competence;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardCashFlowQueryHandler(
    ISalaryRecordRepository salaryRepository,
    IExpenseMonthTotalsReader expenseReader,
    IAllocationCompetenceReader allocationReader,
    ICurrentUser currentUser,
    ICurrentUserPermissions permissions) : IQueryHandler<GetDashboardCashFlowQuery, DashboardCashFlowDto>
{
    public async Task<DashboardCashFlowDto> HandleAsync(
        GetDashboardCashFlowQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var end = new ApplicationCompetence(request.EndYear, request.EndMonth);
        var start = end.AddMonths(-(request.Months - 1));
        var canViewExpenses = permissions.HasPermission(AppPermissions.Expenses.View);
        var canViewAllocations = permissions.HasPermission(AppPermissions.Allocations.View);

        var salaries = await salaryRepository.ListByPeriodAsync(
            userId, start.Year, start.Month, end.Year, end.Month, cancellationToken);
        var salaryByMonth = salaries.ToDictionary(record => (record.Year, record.Month), record => record.NetAmount);

        Dictionary<(int Year, int Month), decimal> expenseByMonth = [];
        if (canViewExpenses)
        {
            var expenseSeries = await expenseReader.GetSeriesAsync(
                userId, start.Year, start.Month, end.Year, end.Month, cancellationToken);
            expenseByMonth = expenseSeries.ToDictionary(
                point => (point.Year, point.Month),
                point => point.TotalFixed + point.TotalVariable);
        }

        Dictionary<(int Year, int Month), decimal> allocationByMonth = [];
        if (canViewAllocations)
        {
            var allocations = await allocationReader.SumAllocatedByMonthAsync(
                userId, start.Year, start.Month, end.Year, end.Month, cancellationToken);
            allocationByMonth = allocations.ToDictionary(
                tuple => (tuple.Year, tuple.Month),
                tuple => tuple.TotalAllocated);
        }

        var points = new List<DashboardCashFlowPointDto>(request.Months);
        var cursor = start;
        for (var index = 0; index < request.Months; index++)
        {
            decimal? net = null;
            decimal? expenses = null;
            decimal? planned = null;
            decimal? free = null;

            if (salaryByMonth.TryGetValue((cursor.Year, cursor.Month), out var netAmount))
            {
                net = netAmount;
                if (canViewExpenses)
                    expenses = expenseByMonth.GetValueOrDefault((cursor.Year, cursor.Month));
                if (canViewAllocations)
                    planned = allocationByMonth.GetValueOrDefault((cursor.Year, cursor.Month));
                if (canViewExpenses && canViewAllocations)
                    free = DashboardMonthComposition.FreeAmount(netAmount, expenses!.Value, planned!.Value, true);
            }

            points.Add(new DashboardCashFlowPointDto(cursor.Year, cursor.Month, net, expenses, planned, free));
            cursor = cursor.AddMonths(1);
        }

        return new DashboardCashFlowDto(points);
    }
}