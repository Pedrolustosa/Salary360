using Salary360.Application.Investments.Dtos;

namespace Salary360.Application.Dashboard.Dtos;

public sealed record DashboardInvestmentsDto(
    decimal TotalCurrentValue,
    decimal TotalNetInvested,
    decimal TotalResult,
    decimal? ReturnPercent,
    bool IsEstimatedFromCost,
    IReadOnlyList<PortfolioCompositionSliceDto> ByClass);