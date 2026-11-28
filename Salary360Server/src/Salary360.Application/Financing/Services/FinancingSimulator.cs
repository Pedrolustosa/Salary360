using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Domain.Common;

namespace Salary360.Application.Financing.Services;

public sealed class FinancingSimulator(
    IRateCalculator rateCalculator,
    IAmortizationScheduleBuilder scheduleBuilder) : IFinancingSimulator
{
    public SystemSimulationSummaryDto Simulate(FinancingSimulationRequestDto request)
    {
        var financedCosts = request.Costs.Where(cost => cost.Financed).Sum(cost => cost.Amount);
        var upfrontCosts = Money.Round(request.Costs.Where(cost => !cost.Financed).Sum(cost => cost.Amount));
        var cetUpfrontCosts = Money.Round(
            request.Costs.Where(cost => cost.CountsTowardCet && !cost.Financed).Sum(cost => cost.Amount));

        var financedAmount = Money.Round(request.AssetValue - request.DownPayment + financedCosts);
        if (financedAmount <= 0m)
            throw new DomainException("Financed amount must be positive.", "must_be_positive");

        var monthlyRate = rateCalculator.ToMonthlyRate(request.RatePercent, request.RateKind);
        var schedule = scheduleBuilder.Build(new AmortizationScheduleRequestDto(
            financedAmount,
            request.TermMonths,
            monthlyRate,
            request.InsurancePercentPerMonth,
            request.MonthlyFee,
            request.System,
            request.Extras,
            request.FirstInstallmentYear,
            request.FirstInstallmentMonth));

        var netLiberated = Money.Round(request.AssetValue - request.DownPayment - cetUpfrontCosts);
        if (netLiberated <= 0m)
            netLiberated = financedAmount;

        var cashFlows = schedule.Schedule.Select(row => row.TotalInstallment).ToList();
        var cetMonthly = rateCalculator.EstimateMonthlyIrr(netLiberated, cashFlows);
        var cetAnnual = rateCalculator.AnnualizeMonthlyRate(cetMonthly);

        var first = schedule.Schedule[0];
        var last = schedule.Schedule[^1];

        return new SystemSimulationSummaryDto(
            request.System,
            financedAmount,
            upfrontCosts,
            first.TotalInstallment,
            last.TotalInstallment,
            schedule.Schedule.Count,
            schedule.TotalInterest,
            schedule.TotalInsurance,
            schedule.TotalFees,
            schedule.TotalPaid,
            cetMonthly,
            cetAnnual,
            schedule.InterestSaved,
            schedule);
    }
}
