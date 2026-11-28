namespace Salary360.Application.Financing.Dtos;

public sealed record FinancingCostDto(
    Guid Id,
    string Name,
    decimal Amount,
    bool Financed,
    bool CountsTowardCet);
