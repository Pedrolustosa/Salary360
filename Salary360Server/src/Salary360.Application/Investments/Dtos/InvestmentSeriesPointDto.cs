namespace Salary360.Application.Investments.Dtos;

public sealed record InvestmentSeriesPointDto(
    int Year,
    int Month,
    decimal CurrentValue,
    decimal NetInvested,
    bool IsEstimatedFromCost);
