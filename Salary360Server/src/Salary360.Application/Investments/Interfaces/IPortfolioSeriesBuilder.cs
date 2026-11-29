using Salary360.Application.Investments.Dtos;
using Salary360.Domain.Entities;

namespace Salary360.Application.Investments.Interfaces;

public interface IPortfolioSeriesBuilder
{
    IReadOnlyList<PortfolioSeriesPointDto> Build(
        IReadOnlyList<Investment> investments, int fromYear, int fromMonth, int toYear, int toMonth);

    IReadOnlyList<InvestmentSeriesPointDto> BuildForInvestment(Investment investment, int toYear, int toMonth);

    int ContributionStreak(IReadOnlyList<Investment> investments, int year, int month);
}
