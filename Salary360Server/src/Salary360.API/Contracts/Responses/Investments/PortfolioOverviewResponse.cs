namespace Salary360.API.Contracts.Responses.Investments;

public sealed record PortfolioOverviewResponse(
    int InvestmentCount,
    decimal TotalNetInvested,
    decimal TotalCurrentValue,
    decimal TotalResult,
    decimal? ReturnPercent,
    bool IsEstimatedFromCost,
    IReadOnlyList<PortfolioCompositionSliceResponse> ByClass,
    IReadOnlyList<PortfolioCompositionSliceResponse> ByType,
    IReadOnlyList<PortfolioHoldingShareResponse> Holdings,
    decimal ContributedThisMonth,
    decimal PlannedThisMonth,
    decimal? RealReturnPercent,
    bool InflationAvailable,
    IReadOnlyList<PortfolioInsightResponse> Insights);
