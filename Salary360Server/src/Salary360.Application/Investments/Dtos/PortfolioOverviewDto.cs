namespace Salary360.Application.Investments.Dtos;

public sealed record PortfolioOverviewDto(
    int InvestmentCount,
    decimal TotalNetInvested,
    decimal TotalCurrentValue,
    decimal TotalResult,
    decimal? ReturnPercent,
    bool IsEstimatedFromCost,
    IReadOnlyList<PortfolioCompositionSliceDto> ByClass,
    IReadOnlyList<PortfolioCompositionSliceDto> ByType,
    IReadOnlyList<PortfolioHoldingShareDto> Holdings,
    decimal ContributedThisMonth,
    decimal PlannedThisMonth,
    decimal? RealReturnPercent,
    bool InflationAvailable,
    IReadOnlyList<PortfolioInsightDto> Insights);
