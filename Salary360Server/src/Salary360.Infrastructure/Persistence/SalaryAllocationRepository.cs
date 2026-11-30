using Microsoft.EntityFrameworkCore;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Infrastructure.Persistence;

public sealed class SalaryAllocationRepository(AppDbContext context, TimeProvider time) : ISalaryAllocationRepository
{
    public Task<SalaryAllocation?> GetByCompetenceAsync(
        Guid userId, int year, int month, CancellationToken cancellationToken = default)
        => context.SalaryAllocations
            .FirstOrDefaultAsync(
                allocation => allocation.UserId == userId
                              && allocation.Year == year
                              && allocation.Month == month,
                cancellationToken);

    public async Task<IReadOnlyList<SalaryAllocation>> ListWithGoalAsync(
        Guid goalId, CancellationToken cancellationToken = default)
        => await context.SalaryAllocations
            .Where(allocation => allocation.Lines.Any(line => line.GoalId == goalId))
            .ToListAsync(cancellationToken);

    public async Task<int> UnlinkGoalAsync(Guid goalId, CancellationToken cancellationToken = default)
    {
        var allocations = await context.SalaryAllocations
            .Where(allocation => allocation.Lines.Any(line => line.GoalId == goalId))
            .ToListAsync(cancellationToken);

        var now = time.GetUtcNow().UtcDateTime;
        var count = 0;
        foreach (var allocation in allocations)
            count += allocation.ClearGoalLinks(goalId, now);

        return count;
    }

    public async Task<int> UnlinkInvestmentAsync(Guid investmentId, CancellationToken cancellationToken = default)
    {
        var allocations = await context.SalaryAllocations
            .Where(allocation => allocation.Lines.Any(line => line.InvestmentId == investmentId))
            .ToListAsync(cancellationToken);

        var now = time.GetUtcNow().UtcDateTime;
        var count = 0;
        foreach (var allocation in allocations)
            count += allocation.ClearInvestmentLinks(investmentId, now);

        return count;
    }

    public async Task<Dictionary<Guid, decimal>> GetPlannedAmountsByInvestmentAsync(
        Guid userId, int year, int month, CancellationToken cancellationToken = default)
    {
        var rows = await context.AllocationLines
            .AsNoTracking()
            .Where(line =>
                line.InvestmentId.HasValue
                && line.Type == AllocationLineType.Investment
                && context.SalaryAllocations.Any(allocation =>
                    allocation.Id == line.SalaryAllocationId
                    && allocation.UserId == userId
                    && allocation.Year == year
                    && allocation.Month == month))
            .GroupBy(line => line.InvestmentId!.Value)
            .Select(group => new { InvestmentId = group.Key, Total = group.Sum(line => line.Amount) })
            .ToListAsync(cancellationToken);

        return rows.ToDictionary(row => row.InvestmentId, row => row.Total);
    }

    public async Task<decimal> SumPlannedForGoalInMonthAsync(
        Guid userId, Guid goalId, int year, int month, CancellationToken cancellationToken = default)
    {
        var sum = await context.AllocationLines
            .AsNoTracking()
            .Where(line =>
                line.GoalId == goalId
                && line.Type == AllocationLineType.Reserve
                && context.SalaryAllocations.Any(allocation =>
                    allocation.Id == line.SalaryAllocationId
                    && allocation.UserId == userId
                    && allocation.Year == year
                    && allocation.Month == month))
            .SumAsync(line => (decimal?)line.Amount, cancellationToken);

        return sum ?? 0m;
    }

    public async Task<IReadOnlyDictionary<Guid, decimal>> SumPlannedForGoalsInMonthAsync(
        Guid userId, IEnumerable<Guid> goalIds, int year, int month, CancellationToken cancellationToken = default)
    {
        var ids = goalIds.Distinct().ToList();
        if (ids.Count == 0)
            return new Dictionary<Guid, decimal>();

        var rows = await context.AllocationLines
            .AsNoTracking()
            .Where(line =>
                line.GoalId.HasValue
                && ids.Contains(line.GoalId.Value)
                && line.Type == AllocationLineType.Reserve
                && context.SalaryAllocations.Any(allocation =>
                    allocation.Id == line.SalaryAllocationId
                    && allocation.UserId == userId
                    && allocation.Year == year
                    && allocation.Month == month))
            .GroupBy(line => line.GoalId!.Value)
            .Select(group => new { GoalId = group.Key, Total = group.Sum(line => line.Amount) })
            .ToListAsync(cancellationToken);

        return rows.ToDictionary(row => row.GoalId, row => row.Total);
    }

    public async Task<IReadOnlyList<(int Year, int Month, decimal TotalAllocated)>> SumAllocatedByMonthAsync(
        Guid userId,
        int fromYear,
        int fromMonth,
        int toYear,
        int toMonth,
        CancellationToken cancellationToken = default)
    {
        var fromKey = fromYear * 100 + fromMonth;
        var toKey = toYear * 100 + toMonth;

        var rows = await (
                from allocation in context.SalaryAllocations.AsNoTracking()
                join line in context.AllocationLines.AsNoTracking() on allocation.Id equals line.SalaryAllocationId
                where allocation.UserId == userId
                let key = allocation.Year * 100 + allocation.Month
                where key >= fromKey && key <= toKey
                group line by new { allocation.Year, allocation.Month }
                into grouped
                select new
                {
                    grouped.Key.Year,
                    grouped.Key.Month,
                    Total = grouped.Sum(line => line.Amount)
                })
            .OrderBy(row => row.Year)
            .ThenBy(row => row.Month)
            .ToListAsync(cancellationToken);

        return rows
            .Select(row => (row.Year, row.Month, Money.Round(row.Total)))
            .ToList();
    }

    public void Add(SalaryAllocation allocation) => context.SalaryAllocations.Add(allocation);

    public void Remove(SalaryAllocation allocation) => context.SalaryAllocations.Remove(allocation);
}
