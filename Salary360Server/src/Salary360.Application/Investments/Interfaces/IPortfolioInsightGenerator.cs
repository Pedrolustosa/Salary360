using Salary360.Application.Investments.Dtos;

namespace Salary360.Application.Investments.Interfaces;

public interface IPortfolioInsightGenerator
{
    IReadOnlyList<PortfolioInsightDto> Generate(
        IReadOnlyList<PortfolioHoldingShareDto> holdings,
        IReadOnlyList<PortfolioCompositionSliceDto> classSlices,
        decimal contributedThisMonth,
        decimal plannedThisMonth,
        int contributionStreakMonths,
        decimal? currentMonthReturnPercent);
}
