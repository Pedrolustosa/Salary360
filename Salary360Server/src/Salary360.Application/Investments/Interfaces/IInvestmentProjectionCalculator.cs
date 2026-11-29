using Salary360.Application.Investments.Dtos;
using Salary360.Domain.Entities;

namespace Salary360.Application.Investments.Interfaces;

public interface IInvestmentProjectionCalculator
{
    InvestmentProjectionDto Calculate(
        decimal startValue,
        decimal monthlyContribution,
        decimal annualRatePercent,
        int horizonMonths,
        int startYear,
        int startMonth);

    decimal FutureValue(decimal startValue, decimal monthlyContribution, decimal annualRatePercent, int months);

    decimal AverageNetContribution(IReadOnlyList<Investment> investments, int year, int month, int months);
}
