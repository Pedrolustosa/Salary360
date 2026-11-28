namespace Salary360.API.Contracts.Responses.Allocations;

public sealed record SalaryAllocationResponse(
    Guid Id,
    int Year,
    int Month,
    decimal TotalReserve,
    decimal TotalInvestment,
    decimal TotalAllocated,
    IReadOnlyList<AllocationLineResponse> Lines,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
