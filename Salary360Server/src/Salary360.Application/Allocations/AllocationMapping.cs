using Salary360.Application.Allocations.Dtos;
using Salary360.Domain.Entities;

namespace Salary360.Application.Allocations;

public static class AllocationMapping
{
    public static SalaryAllocationDto ToDto(
        this SalaryAllocation allocation,
        IReadOnlyDictionary<Guid, string>? goalNames = null,
        IReadOnlyDictionary<Guid, string>? investmentNames = null)
        => new(
            allocation.Id,
            allocation.Year,
            allocation.Month,
            allocation.TotalReserve,
            allocation.TotalInvestment,
            allocation.TotalAllocated,
            allocation.Lines
                .OrderBy(line => line.Order)
                .Select(line => new AllocationLineDto(
                    line.Id,
                    line.Name,
                    line.Type,
                    line.Amount,
                    line.Order,
                    line.GoalId,
                    line.GoalId is { } goalId && goalNames is not null && goalNames.TryGetValue(goalId, out var goalName)
                        ? goalName
                        : null,
                    line.InvestmentId,
                    line.InvestmentId is { } investmentId
                    && investmentNames is not null
                    && investmentNames.TryGetValue(investmentId, out var investmentName)
                        ? investmentName
                        : null))
                .ToList(),
            allocation.CreatedAtUtc,
            allocation.UpdatedAtUtc);
}
