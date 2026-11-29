using Salary360.Application.Investments.Dtos;
using Salary360.Domain.Entities;

namespace Salary360.Application.Investments.Interfaces;

public interface IInvestmentReturnCalculator
{
    decimal? ModifiedDietz(decimal startValue, decimal endValue, decimal netFlows);

    IReadOnlyList<MonthlyReturnPointDto> BuildMonthlyReturns(
        Investment investment, int fromYear, int fromMonth, int toYear, int toMonth);

    decimal? PortfolioMonthReturnPercent(IReadOnlyList<Investment> investments, int year, int month);

    decimal? RealReturnPercent(decimal nominalReturnPercent, decimal inflationPercent);
}
