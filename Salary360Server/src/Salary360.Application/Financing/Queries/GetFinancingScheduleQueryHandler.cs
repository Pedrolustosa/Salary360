using Salary360.Application.Common.Exceptions;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Queries;

public sealed class GetFinancingScheduleQueryHandler(
    IFinancingPlanRepository planRepository,
    IFinancingSimulator simulator,
    ICurrentUser currentUser) : IQueryHandler<GetFinancingScheduleQuery, PagedFinancingScheduleDto>
{
    public async Task<PagedFinancingScheduleDto> HandleAsync(
        GetFinancingScheduleQuery request, CancellationToken cancellationToken = default)
    {
        var plan = await planRepository.GetByIdForUserAsync(request.PlanId, currentUser.GetUserId(), cancellationToken)
            ?? throw new NotFoundException("FinancingPlan", request.PlanId, "plan_not_found");

        var proposal = ResolveProposal(plan, request.ProposalId);
        IReadOnlyList<FinancingExtraPaymentInputDto> extras = [];
        int? firstYear = null;
        int? firstMonth = null;

        if (plan.Status == FinancingPlanStatus.Contracted
            && plan.ContractedProposalId == proposal.Id)
        {
            extras = FinancingProposalSimulation.ToExtraInputs(plan.ExtraPayments);
            firstYear = plan.FirstInstallmentYear;
            firstMonth = plan.FirstInstallmentMonth;
        }

        var summary = FinancingProposalSimulation.Simulate(
            simulator, plan, proposal, extras, firstYear, firstMonth);

        var schedule = summary.Schedule.Schedule;
        var total = schedule.Count;
        var items = schedule
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        return new PagedFinancingScheduleDto(
            items,
            total,
            request.Page,
            request.PageSize,
            summary.InterestSaved);
    }

    private static Domain.Entities.FinancingProposal ResolveProposal(
        Domain.Entities.FinancingPlan plan, Guid? proposalId)
    {
        if (proposalId is Guid id)
        {
            return plan.Proposals.FirstOrDefault(proposal => proposal.Id == id)
                ?? throw new NotFoundException("FinancingProposal", id, "proposal_not_found");
        }

        if (plan.Status == FinancingPlanStatus.Contracted)
            return plan.GetContractedProposal();

        return plan.Proposals.OrderBy(proposal => proposal.Institution).FirstOrDefault()
            ?? throw new Domain.Common.DomainException("At least one proposal is required.", "proposal_required");
    }
}
