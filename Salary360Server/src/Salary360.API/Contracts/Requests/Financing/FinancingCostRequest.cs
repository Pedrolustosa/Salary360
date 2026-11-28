namespace Salary360.API.Contracts.Requests.Financing;

public sealed record FinancingCostRequest(
    string Name,
    decimal Amount,
    bool Financed,
    bool CountsTowardCet);
