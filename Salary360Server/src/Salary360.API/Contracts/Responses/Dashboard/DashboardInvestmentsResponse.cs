using Salary360.API.Contracts.Responses.Investments;

namespace Salary360.API.Contracts.Responses.Dashboard;

public sealed record DashboardInvestmentsResponse(
    decimal TotalCurrentValue,
    decimal TotalNetInvested,
    decimal TotalResult,
    decimal? ReturnPercent,
    bool IsEstimatedFromCost,
    IReadOnlyList<PortfolioCompositionSliceResponse> ByClass);