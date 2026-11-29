namespace Salary360.Application.Investments.Dtos;

public sealed record InvestmentProjectionPointDto(
    int Year,
    int Month,
    decimal Conservative,
    decimal Base,
    decimal Optimistic,
    decimal Contributed);
