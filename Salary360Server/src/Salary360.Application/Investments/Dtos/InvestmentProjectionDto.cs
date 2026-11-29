namespace Salary360.Application.Investments.Dtos;

public sealed record InvestmentProjectionDto(
    decimal StartValue,
    decimal MonthlyContribution,
    int HorizonMonths,
    IReadOnlyList<InvestmentProjectionScenarioDto> Scenarios,
    IReadOnlyList<InvestmentProjectionPointDto> Series);
