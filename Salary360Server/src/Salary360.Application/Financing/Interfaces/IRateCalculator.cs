using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Interfaces;

public interface IRateCalculator
{
    decimal ToMonthlyRate(decimal ratePercent, RateKind kind);

    decimal EstimateMonthlyIrr(decimal initialOutflow, IReadOnlyList<decimal> monthlyCashFlows);

    decimal AnnualizeMonthlyRate(decimal monthlyRate);

    decimal Power(decimal value, int exponent);
}
