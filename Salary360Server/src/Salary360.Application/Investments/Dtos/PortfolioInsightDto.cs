namespace Salary360.Application.Investments.Dtos;

public sealed record PortfolioInsightDto(
    string Code,
    IReadOnlyDictionary<string, object> Params);
