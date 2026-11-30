using Salary360.Application.Allocations.Interfaces;
using Salary360.Application.Common;
using Salary360.Application.Dashboard;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Expenses.Interfaces;
using Salary360.Application.Interfaces.Persistence;

namespace Salary360.Application.Dashboard.Attention.Providers;

public sealed class AllocationAttentionProvider(
    IAllocationCompetenceReader allocationReader,
    IExpenseMonthTotalsReader expenseReader,
    ISalaryRecordRepository salaryRepository) : IAttentionProvider
{
    public int GetOrder() => 20;

    public string GetRequiredPermission() => AppPermissions.Allocations.View;

    public async Task<IReadOnlyList<AttentionItemDto>> GetAsync(
        AttentionContext context, CancellationToken cancellationToken = default)
    {
        var allocation = await allocationReader.GetByCompetenceAsync(
            context.UserId, context.Year, context.Month, cancellationToken);
        if (allocation is null)
        {
            return
            [
                new AttentionItemDto(
                    "allocation_missing",
                    AttentionSeverity.Warning,
                    GetOrder(),
                    new Dictionary<string, object> { ["year"] = context.Year, ["month"] = context.Month },
                    "allocations",
                    null)
            ];
        }

        var salary = await salaryRepository.GetByCompetenceAsync(
            context.UserId, context.Year, context.Month, cancellationToken);
        if (salary is null)
            return [];

        var expenses = await expenseReader.GetMonthSummaryAsync(
            context.UserId, context.Year, context.Month, cancellationToken);
        var planned = DashboardMonthComposition.PlannedSavings(allocation.TotalAllocated);
        var free = DashboardMonthComposition.FreeAmount(salary.NetAmount, expenses.Total, planned, true);
        var situation = DashboardMonthComposition.Situation(free);
        if (situation is AllocationSituation.Deficit)
        {
            return
            [
                new AttentionItemDto(
                    "allocation_deficit",
                    AttentionSeverity.Critical,
                    GetOrder(),
                    new Dictionary<string, object> { ["amount"] = Math.Abs(free ?? 0m) },
                    "allocations",
                    null)
            ];
        }

        if (situation is AllocationSituation.Surplus)
        {
            return
            [
                new AttentionItemDto(
                    "allocation_surplus",
                    AttentionSeverity.Info,
                    GetOrder(),
                    new Dictionary<string, object> { ["amount"] = free ?? 0m },
                    "allocations",
                    null)
            ];
        }

        return [];
    }
}