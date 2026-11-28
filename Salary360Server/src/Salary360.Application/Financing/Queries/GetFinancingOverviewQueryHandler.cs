using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Goals;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Common;

namespace Salary360.Application.Financing.Queries;

public sealed class GetFinancingOverviewQueryHandler(
    IFinancingPlanRepository planRepository,
    ISalaryRecordRepository salaryRepository,
    IFinancingSimulator simulator,
    ICurrentUser currentUser,
    TimeProvider time) : IQueryHandler<GetFinancingOverviewQuery, FinancingOverviewDto>
{
    public async Task<FinancingOverviewDto> HandleAsync(
        GetFinancingOverviewQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var plans = await planRepository.ListContractedForUserAsync(userId, cancellationToken);
        var (year, month) = GoalCompetence.Current(time);
        var currentKey = year * 100 + month;

        decimal outstanding = 0m;
        decimal nextTotal = 0m;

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
            if (currentInstallment is not null)
                nextTotal = Money.Round(nextTotal + currentInstallment.TotalInstallment);

            var remaining = schedule
                .Where(row => row.Year is int y && row.Month is int m && y * 100 + m > currentKey)
                .ToList();

            if (remaining.Count > 0)
            {
                var next = remaining[0];
                outstanding = Money.Round(
                    outstanding + next.ClosingBalance + next.Amortization + next.ExtraAmount);
            }
        }

        var salary = await salaryRepository.GetByCompetenceAsync(userId, year, month, cancellationToken);
        decimal? net = salary?.NetAmount;
        decimal? percent = null;
        if (net is > 0m)
            percent = Money.Round(nextTotal / net.Value * 100m);

        return new FinancingOverviewDto(outstanding, nextTotal, percent, net, plans.Count);
    }
}
