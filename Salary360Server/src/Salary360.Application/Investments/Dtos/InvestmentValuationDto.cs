namespace Salary360.Application.Investments.Dtos;

public sealed record InvestmentValuationDto(
    Guid Id,
    int Year,
    int Month,
    decimal MarketValue,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
