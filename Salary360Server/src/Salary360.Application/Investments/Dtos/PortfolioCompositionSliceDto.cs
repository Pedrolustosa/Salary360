namespace Salary360.Application.Investments.Dtos;

public sealed record PortfolioCompositionSliceDto(
    string Key,
    decimal Value,
    decimal SharePercent);
