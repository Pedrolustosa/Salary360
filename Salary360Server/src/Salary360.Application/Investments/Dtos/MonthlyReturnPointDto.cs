namespace Salary360.Application.Investments.Dtos;

public sealed record MonthlyReturnPointDto(
    int Year,
    int Month,
    decimal ReturnPercent);
