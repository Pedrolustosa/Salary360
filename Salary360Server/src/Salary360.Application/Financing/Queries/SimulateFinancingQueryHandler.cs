using Microsoft.Extensions.Options;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Settings;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Queries;

public sealed class SimulateFinancingQueryHandler(
    IFinancingSimulator simulator,
    IFinancingComparer comparer,
    IFinancingInsightGenerator insightGenerator,
    ICurrentUser currentUser,
    ISalaryRecordRepository salaryRepository,
    IOptions<FinancingSettings> financingOptions) : IQueryHandler<SimulateFinancingQuery, SimulationResultDto>
{
    public async Task<SimulationResultDto> HandleAsync(
        SimulateFinancingQuery request,
        CancellationToken cancellationToken = default)
    {
        var settings = financingOptions.Value;
        var systems = new List<SystemSimulationSummaryDto>();

        foreach (var system in request.Systems.Distinct())
        {
            systems.Add(simulator.Simulate(new FinancingSimulationRequestDto(
                request.AssetValue,
                request.DownPayment,
                request.TermMonths,
                system,
                request.RateKind,
                request.RatePercent,
                request.InsurancePercentPerMonth,
                request.MonthlyFee,
                request.Costs,
                request.Extras,
                request.FirstInstallmentYear,
                request.FirstInstallmentMonth)));
        }

        var sac = systems.FirstOrDefault(system => system.System == AmortizationSystem.Sac);
        var price = systems.FirstOrDefault(system => system.System == AmortizationSystem.Price);
        var comparison = systems.Count > 1 ? comparer.Compare(sac, price) : null;

        IncomeCommitmentDto? incomeCommitment = null;
        if (request.IncludeIncomeCommitment)
        {
            var netSalary = await ResolveNetSalaryAsync(
                request.FirstInstallmentYear,
                request.FirstInstallmentMonth,
                cancellationToken);

            decimal? firstInstallment = systems.Count == 0
                ? null
                : systems.Max(system => system.FirstInstallment);

            decimal? commitmentPercent = null;
            bool? exceeds = null;
            if (netSalary is > 0m && firstInstallment is not null)
            {
                commitmentPercent = Money.Round(firstInstallment.Value / netSalary.Value * 100m);
                exceeds = commitmentPercent > settings.RecommendedIncomeCommitmentPercent;
            }

            incomeCommitment = new IncomeCommitmentDto(
                netSalary,
                firstInstallment,
                commitmentPercent,
                settings.RecommendedIncomeCommitmentPercent,
                exceeds);
        }

        var insights = insightGenerator.Generate(
            systems,
            comparison,
            incomeCommitment,
            request.AssetValue,
            request.DownPayment,
            settings.RecommendedIncomeCommitmentPercent);

        var financedAmount = systems.FirstOrDefault()?.FinancedAmount
            ?? Money.Round(request.AssetValue - request.DownPayment);
        var upfrontCosts = systems.FirstOrDefault()?.UpfrontCosts ?? 0m;

        return new SimulationResultDto(
            request.AssetValue,
            request.DownPayment,
            financedAmount,
            upfrontCosts,
            systems,
            comparison,
            insights,
            incomeCommitment);
    }

    private async Task<decimal?> ResolveNetSalaryAsync(
        int? year,
        int? month,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        if (year is not null && month is not null)
        {
            var byCompetence = await salaryRepository.GetByCompetenceAsync(
                userId, year.Value, month.Value, cancellationToken);
            if (byCompetence is not null)
                return byCompetence.NetAmount;
        }

        var latest = await salaryRepository.GetLatestCompetenceAsync(userId, cancellationToken);
        if (latest is null)
            return null;

        var record = await salaryRepository.GetByCompetenceAsync(
            userId, latest.Value.Year, latest.Value.Month, cancellationToken);
        return record?.NetAmount;
    }
}
