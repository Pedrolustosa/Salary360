namespace Salary360.API.Contracts.Responses.Investments;

public sealed record InvestmentValuationResponse(
    Guid Id,
    int Year,
    int Month,
    decimal MarketValue,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
