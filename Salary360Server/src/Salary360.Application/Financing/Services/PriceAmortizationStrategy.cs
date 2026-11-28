using Salary360.Application.Financing.Interfaces;
using Salary360.Domain.Common;

namespace Salary360.Application.Financing.Services;

public sealed class PriceAmortizationStrategy(IRateCalculator rateCalculator) : IAmortizationStrategy
{
    public decimal ComputeBaseInstallment(decimal principal, decimal monthlyRate, int termMonths)
    {
        if (termMonths <= 0)
            return 0m;

        if (monthlyRate == 0m)
            return Money.Round(principal / termMonths);

        var factor = rateCalculator.Power(1m + monthlyRate, termMonths);
        var pmt = principal * monthlyRate * factor / (factor - 1m);
        return Money.Round(pmt);
    }

    public decimal ComputeAmortization(
        decimal openingBalance,
        decimal interest,
        decimal baseInstallment,
        decimal fixedAmortization,
        int remainingMonthsIncludingCurrent)
    {
        _ = fixedAmortization;
        _ = remainingMonthsIncludingCurrent;
        var amortization = baseInstallment - interest;
        if (amortization < 0m)
            amortization = 0m;

        if (amortization > openingBalance)
            amortization = openingBalance;

        return Money.Round(amortization);
    }
}
