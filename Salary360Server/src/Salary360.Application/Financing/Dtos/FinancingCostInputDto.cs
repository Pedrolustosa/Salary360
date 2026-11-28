namespace Salary360.Application.Financing.Dtos;

public sealed record FinancingCostInputDto(
    string Name,
    decimal Amount,
    bool Financed,
    bool CountsTowardCet);
