using Salary360.Application.Allocations.Dtos;

namespace Salary360.Application.Allocations.Interfaces;

public interface IAllocationCompetenceReader
{
    Task<SalaryAllocationDto?> GetByCompetenceAsync(
        Guid userId, int year, int month, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<(int Year, int Month, decimal TotalAllocated)>> SumAllocatedByMonthAsync(
        Guid userId,
        int fromYear,
        int fromMonth,
        int toYear,
        int toMonth,
        CancellationToken cancellationToken = default);
}