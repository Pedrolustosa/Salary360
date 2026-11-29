namespace Salary360.API.Contracts.Responses.Investments;

public sealed record PortfolioInsightResponse(
    string Code,
    IReadOnlyDictionary<string, object> Params);
