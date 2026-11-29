namespace Salary360.API.Contracts.Responses.Investments;

public sealed record PortfolioSeriesPointResponse(
    int Year,
    int Month,
    decimal CurrentValue,
    decimal NetInvested,
    bool IsEstimatedFromCost);
