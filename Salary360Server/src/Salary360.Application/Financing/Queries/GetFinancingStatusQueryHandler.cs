using Salary360.Application.Common.Exceptions;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Queries;

public sealed class GetFinancingStatusQueryHandler(
    IFinancingPlanRepository planRepository,
    IFinancingSimulator simulator,
    ICurrentUser currentUser,
    TimeProvider time) : IQueryHandler<GetFinancingStatusQuery, FinancingStatusDto>
{
    public async Task<FinancingStatusDto> HandleAsync(
        GetFinancingStatusQuery request, CancellationToken cancellationToken = default)
    {
        var plan = await planRepository.GetByIdForUserAsync(request.PlanId, currentUser.GetUserId(), cancellationToken)
            ?? throw new NotFoundException("FinancingPlan", request.PlanId, "plan_not_found");

        if (plan.Status != FinancingPlanStatus.Contracted)
            throw new ConflictException("Plan is not contracted.", "plan_not_contracted");

        var proposal = plan.GetContractedProposal();
        var extras = FinancingProposalSimulation.ToExtraInputs(plan.ExtraPayments);
        var summary = FinancingProposalSimulation.Simulate(
            simulator,
            plan,
            proposal,
            extras,
            plan.FirstInstallmentYear,
            plan.FirstInstallmentMonth);

        var now = time.GetUtcNow();
        var currentKey = now.Year * 100 + now.Month;
        var schedule = summary.Schedule.Schedule;

        var paidRows = schedule
            .Where(row => row.Year is int year && row.Month is int month && year * 100 + month <= currentKey)
            .ToList();
        var remainingRows = schedule
            .Where(row => row.Year is int year && row.Month is int month && year * 100 + month > currentKey)
            .ToList();

        var outstanding = remainingRows.Count == 0
            ? 0m
            : remainingRows[0].ClosingBalance + remainingRows[0].Amortization + remainingRows[0].ExtraAmount;
        if (remainingRows.Count > 0)
        {
            var next = remainingRows[0];
            outstanding = Money.Round(next.ClosingBalance + next.Amortization + next.ExtraAmount);
        }

        var nextRow = remainingRows.FirstOrDefault();
        var last = schedule.LastOrDefault();

        return new FinancingStatusDto(
            paidRows.Count,
            remainingRows.Count,
            Money.Round(outstanding),
            nextRow?.TotalInstallment,
            nextRow?.Year,
            nextRow?.Month,
            Money.Round(paidRows.Sum(row => row.TotalInstallment)),
            Money.Round(remainingRows.Sum(row => row.Interest)),
            last?.Year,
            last?.Month,
            summary.InterestSaved);
    }
}
