namespace Salary360.API.Contracts.Responses.Investments;

public sealed record PortfolioCompositionSliceResponse(
    string Key,
    decimal Value,
    decimal SharePercent);
