namespace Salary360.API.Contracts.Responses.Financing;

public sealed record FinancingCostResponse(
    Guid Id,
    string Name,
    decimal Amount,
    bool Financed,
    bool CountsTowardCet);
