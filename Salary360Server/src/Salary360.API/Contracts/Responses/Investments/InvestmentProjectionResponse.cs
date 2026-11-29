namespace Salary360.API.Contracts.Responses.Investments;

public sealed record InvestmentProjectionResponse(
    decimal StartValue,
    decimal MonthlyContribution,
    int HorizonMonths,
    IReadOnlyList<InvestmentProjectionScenarioResponse> Scenarios,
    IReadOnlyList<InvestmentProjectionPointResponse> Series);
