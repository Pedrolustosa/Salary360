namespace Salary360.API.Contracts.Requests.Investments;

public sealed record SetInvestmentValuationRequest(
    int Year,
    int Month,
    decimal MarketValue);
