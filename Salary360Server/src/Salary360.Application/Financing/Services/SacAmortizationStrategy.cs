using Salary360.Application.Financing.Interfaces;
using Salary360.Domain.Common;

namespace Salary360.Application.Financing.Services;

public sealed class SacAmortizationStrategy : IAmortizationStrategy
{
    public decimal ComputeBaseInstallment(decimal principal, decimal monthlyRate, int termMonths)
    {
        _ = monthlyRate;
        if (termMonths <= 0)
            return 0m;

        return Money.Round(principal / termMonths);
    }

    public decimal ComputeAmortization(
        decimal openingBalance,
        decimal interest,
        decimal baseInstallment,
        decimal fixedAmortization,
        int remainingMonthsIncludingCurrent)
    {
        _ = interest;
        _ = baseInstallment;

        if (remainingMonthsIncludingCurrent <= 0)
            return Money.Round(openingBalance);

        var amortization = fixedAmortization;
        if (amortization > openingBalance)
            amortization = openingBalance;

        return Money.Round(amortization);
    }
}
