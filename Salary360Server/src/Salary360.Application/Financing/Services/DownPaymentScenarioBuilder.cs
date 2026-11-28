using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Services;

public sealed class DownPaymentScenarioBuilder(
    IRateCalculator rateCalculator,
    IAmortizationStrategyFactory strategyFactory) : IDownPaymentScenarioBuilder
{
    public IReadOnlyList<DownPaymentScenarioPointDto> Build(DownPaymentScenarioRequestDto request)
    {
        if (request.MinPercent < 0m || request.MaxPercent > 100m || request.StepPercent <= 0m
            || request.MinPercent > request.MaxPercent)
        {
            throw new DomainException("Invalid down payment scenario range.", "invalid_scenario_range");
        }

        var points = new List<DownPaymentScenarioPointDto>();
        var monthlyRate = rateCalculator.ToMonthlyRate(request.RatePercent, request.RateKind);
        var strategy = strategyFactory.Get(request.System);

        for (var percent = request.MinPercent; percent <= request.MaxPercent + 0.0000001m; percent += request.StepPercent)
        {
            if (points.Count >= 20)
                break;

            var roundedPercent = Money.Round(percent);
            var downPayment = Money.Round(request.AssetValue * roundedPercent / 100m);
            var financed = Money.Round(request.AssetValue - downPayment);
            if (financed <= 0m)
                continue;

            decimal firstInstallment;
            if (request.System == AmortizationSystem.Price)
            {
                var baseInstallment = strategy.ComputeBaseInstallment(financed, monthlyRate, request.TermMonths);
                var interest = Money.Round(financed * monthlyRate);
                var insurance = Money.Round(financed * (request.InsurancePercentPerMonth / 100m));
                firstInstallment = Money.Round(baseInstallment + insurance + request.MonthlyFee);
            }
            else
            {
                var amortization = strategy.ComputeBaseInstallment(financed, monthlyRate, request.TermMonths);
                var interest = Money.Round(financed * monthlyRate);
                var insurance = Money.Round(financed * (request.InsurancePercentPerMonth / 100m));
                firstInstallment = Money.Round(amortization + interest + insurance + request.MonthlyFee);
            }

            points.Add(new DownPaymentScenarioPointDto(roundedPercent, downPayment, financed, firstInstallment));
        }

        return points;
    }
}
