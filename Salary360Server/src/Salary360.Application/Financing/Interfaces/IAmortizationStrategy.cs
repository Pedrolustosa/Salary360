namespace Salary360.Application.Financing.Interfaces;

public interface IAmortizationStrategy
{
    decimal ComputeBaseInstallment(decimal principal, decimal monthlyRate, int termMonths);

    decimal ComputeAmortization(
        decimal openingBalance,
        decimal interest,
        decimal baseInstallment,
        decimal fixedAmortization,
        int remainingMonthsIncludingCurrent);
}
