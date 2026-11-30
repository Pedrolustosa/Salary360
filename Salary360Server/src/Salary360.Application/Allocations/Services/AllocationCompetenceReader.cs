using Salary360.Application.Allocations;
using Salary360.Application.Allocations.Dtos;
using Salary360.Application.Allocations.Interfaces;
using Salary360.Application.Interfaces.Persistence;

namespace Salary360.Application.Allocations.Services;

public sealed class AllocationCompetenceReader(
    ISalaryAllocationRepository allocationRepository,
    IGoalRepository goalRepository,
    IInvestmentRepository investmentRepository) : IAllocationCompetenceReader
{
    public async Task<SalaryAllocationDto?> GetByCompetenceAsync(
        Guid userId, int year, int month, CancellationToken cancellationToken = default)
    {
        var allocation = await allocationRepository.GetByCompetenceAsync(userId, year, month, cancellationToken);
        if (allocation is null)
            return null;

        var goalIds = allocation.Lines
            .Where(line => line.GoalId.HasValue)
            .Select(line => line.GoalId!.Value)
            .Distinct();
        var investmentIds = allocation.Lines
            .Where(line => line.InvestmentId.HasValue)
            .Select(line => line.InvestmentId!.Value)
            .Distinct();

        var goalNames = await goalRepository.GetNamesByIdsAsync(userId, goalIds, cancellationToken);
        var investmentNames = await investmentRepository.GetNamesByIdsAsync(userId, investmentIds, cancellationToken);
        return allocation.ToDto(goalNames, investmentNames);
    }

    public Task<IReadOnlyList<(int Year, int Month, decimal TotalAllocated)>> SumAllocatedByMonthAsync(
        Guid userId,
        int fromYear,
        int fromMonth,
        int toYear,
        int toMonth,
        CancellationToken cancellationToken = default)
        => allocationRepository.SumAllocatedByMonthAsync(
            userId, fromYear, fromMonth, toYear, toMonth, cancellationToken);
}