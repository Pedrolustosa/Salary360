using Salary360.Application.Financing;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Common;

namespace Salary360.Application.Financing.Services;

public sealed class ContractedFinancingSnapshotReader(
    IFinancingPlanRepository planRepository,
    ISalaryRecordRepository salaryRepository,
    IFinancingSimulator simulator) : IContractedFinancingSnapshotReader
{
    public async Task<ContractedFinancingSnapshotDto> GetAsync(
        Guid userId, int year, int month, CancellationToken cancellationToken = default)
    {
        var plans = await planRepository.ListContractedForUserAsync(userId, cancellationToken);
        var currentKey = year * 100 + month;

        decimal outstandingTotal = 0m;
        decimal nextTotal = 0m;
        var items = new List<ContractedFinancingPlanSnapshotItemDto>(plans.Count);

        foreach (var plan in plans)
        {
            var proposal = plan.GetContractedProposal();
            var extras = FinancingProposalSimulation.ToExtraInputs(plan.ExtraPayments);
            var summary = FinancingProposalSimulation.Simulate(
                simulator,
                plan,
                proposal,
                extras,
                plan.FirstInstallmentYear,
                plan.FirstInstallmentMonth);

            var schedule = summary.Schedule.Schedule;
            var currentInstallment = schedule.FirstOrDefault(row => row.Year == year && row.Month == month);
            decimal? currentAmount = null;
            if (currentInstallment is not null)
            {
                currentAmount = Money.Round(currentInstallment.TotalInstallment);
                nextTotal = Money.Round(nextTotal + currentAmount.Value);
            }

            var remaining = schedule
                .Where(row => row.Year is int y && row.Month is int m && y * 100 + m > currentKey)
                .ToList();

            decimal planOutstanding = 0m;
            int? nextYear = null;
            int? nextMonth = null;
            int? endYear = null;
            int? endMonth = null;

            if (remaining.Count > 0)
            {
                var next = remaining[0];
                planOutstanding = Money.Round(next.ClosingBalance + next.Amortization + next.ExtraAmount);
                outstandingTotal = Money.Round(outstandingTotal + planOutstanding);
                nextYear = next.Year;
                nextMonth = next.Month;

                var last = remaining[^1];
                endYear = last.Year;
                endMonth = last.Month;
            }

            items.Add(new ContractedFinancingPlanSnapshotItemDto(
                plan.Id,
                plan.Name,
                planOutstanding,
                currentAmount,
                nextYear,
                nextMonth,
                endYear,
                endMonth,
                null));
        }

        var salary = await salaryRepository.GetByCompetenceAsync(userId, year, month, cancellationToken);
        decimal? net = salary?.NetAmount;
        decimal? percent = null;
        if (net is > 0m)
        {
            percent = Money.Round(nextTotal / net.Value * 100m);
            items = items
                .Select(item =>
                {
                    if (item.CurrentMonthInstallment is not > 0m)
                        return item;

                    var planPercent = Money.Round(item.CurrentMonthInstallment.Value / net.Value * 100m);
                    return item with { PercentOfNet = planPercent };
                })
                .ToList();
        }

        return new ContractedFinancingSnapshotDto(
            outstandingTotal,
            nextTotal,
            percent,
            net,
            plans.Count,
            items);
    }
}