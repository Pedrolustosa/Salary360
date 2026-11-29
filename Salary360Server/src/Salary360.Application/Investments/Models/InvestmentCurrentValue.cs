namespace Salary360.Application.Investments.Models;

public sealed record InvestmentCurrentValue(
    decimal Value,
    bool IsEstimatedFromCost,
    int? AsOfYear,
    int? AsOfMonth);
