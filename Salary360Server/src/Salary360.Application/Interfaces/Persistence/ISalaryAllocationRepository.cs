using Salary360.Domain.Entities;

namespace Salary360.Application.Interfaces.Persistence;

public interface ISalaryAllocationRepository
{
    Task<SalaryAllocation?> GetByCompetenceAsync(
        Guid userId, int year, int month, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SalaryAllocation>> ListWithGoalAsync(
        Guid goalId, CancellationToken cancellationToken = default);

    Task<int> UnlinkGoalAsync(Guid goalId, CancellationToken cancellationToken = default);

    Task<int> UnlinkInvestmentAsync(Guid investmentId, CancellationToken cancellationToken = default);

    Task<Dictionary<Guid, decimal>> GetPlannedAmountsByInvestmentAsync(
        Guid userId, int year, int month, CancellationToken cancellationToken = default);

    Task<decimal> SumPlannedForGoalInMonthAsync(
        Guid userId, Guid goalId, int year, int month, CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<Guid, decimal>> SumPlannedForGoalsInMonthAsync(
        Guid userId, IEnumerable<Guid> goalIds, int year, int month, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<(int Year, int Month, decimal TotalAllocated)>> SumAllocatedByMonthAsync(
        Guid userId,
        int fromYear,
        int fromMonth,
        int toYear,
        int toMonth,
        CancellationToken cancellationToken = default);

    void Add(SalaryAllocation allocation);

    void Remove(SalaryAllocation allocation);
}
