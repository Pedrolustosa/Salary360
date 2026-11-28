namespace Salary360.API.Contracts.Requests.Allocations;

public sealed record SaveAllocationRequest(
    int Year,
    int Month,
    IReadOnlyList<AllocationLineRequest> Lines);
