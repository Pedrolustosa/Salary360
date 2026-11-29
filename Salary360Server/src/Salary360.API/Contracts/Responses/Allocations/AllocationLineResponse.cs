using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Allocations;

public sealed record AllocationLineResponse(
    Guid Id,
    string Name,
    AllocationLineType Type,
    decimal Amount,
    int Order,
    Guid? GoalId,
    string? GoalName,
    Guid? InvestmentId,
    string? InvestmentName);
