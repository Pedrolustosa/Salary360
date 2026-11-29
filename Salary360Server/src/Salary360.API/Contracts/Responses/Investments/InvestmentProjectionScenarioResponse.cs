namespace Salary360.API.Contracts.Responses.Investments;

public sealed record InvestmentProjectionScenarioResponse(
    string Key,
    decimal AnnualRatePercent,
    decimal FinalValue,
    decimal TotalContributed,
    decimal TotalReturn);
