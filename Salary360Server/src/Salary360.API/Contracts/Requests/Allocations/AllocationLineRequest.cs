using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Requests.Allocations;

public sealed record AllocationLineRequest(
    string Name,
    AllocationLineType Type,
    decimal Amount,
    Guid? GoalId,
    Guid? InvestmentId);
