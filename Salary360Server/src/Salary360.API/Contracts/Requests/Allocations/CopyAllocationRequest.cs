namespace Salary360.API.Contracts.Requests.Allocations;

public sealed record CopyAllocationRequest(
    int FromYear,
    int FromMonth,
    int ToYear,
    int ToMonth);
