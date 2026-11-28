namespace Salary360.Application.Allocations.Dtos;

public sealed record SalaryAllocationDto(
    Guid Id,
    int Year,
    int Month,
    decimal TotalReserve,
    decimal TotalInvestment,
    decimal TotalAllocated,
    IReadOnlyList<AllocationLineDto> Lines,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
