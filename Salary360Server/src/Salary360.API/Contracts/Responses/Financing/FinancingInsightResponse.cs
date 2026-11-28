namespace Salary360.API.Contracts.Responses.Financing;

public sealed record FinancingInsightResponse(
    string Code,
    IReadOnlyDictionary<string, object> Params);
