namespace Salary360.Application.Financing.Dtos;

public sealed record FinancingInsightDto(
    string Code,
    IReadOnlyDictionary<string, object> Params);
