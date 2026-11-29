namespace Salary360.Application.Investments.Dtos;

public sealed record InvestmentProjectionScenarioDto(
    string Key,
    decimal AnnualRatePercent,
    decimal FinalValue,
    decimal TotalContributed,
    decimal TotalReturn);
