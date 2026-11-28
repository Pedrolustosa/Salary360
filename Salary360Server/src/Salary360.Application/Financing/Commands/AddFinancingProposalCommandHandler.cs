using Salary360.Application.Common.Exceptions;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Financing.Commands;

public sealed class AddFinancingProposalCommandHandler(
    IFinancingPlanRepository planRepository,
    IFinancingSimulator simulator,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<AddFinancingProposalCommand, FinancingProposalSummaryDto>
{
    public async Task<FinancingProposalSummaryDto> HandleAsync(
        AddFinancingProposalCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var plan = await planRepository.GetByIdForUserAsync(request.PlanId, userId, cancellationToken)
            ?? throw new NotFoundException("FinancingPlan", request.PlanId, "plan_not_found");

        var costs = request.Costs
            .Select(cost => (cost.Name, cost.Amount, cost.Financed, cost.CountsTowardCet))
            .ToList();

        var now = time.GetUtcNow().UtcDateTime;
        var proposal = plan.AddProposal(
            request.Institution,
            request.AmortizationSystem,
            request.RateKind,
            request.RatePercent,
            request.InsurancePercentPerMonth,
            request.MonthlyFee,
            request.Notes,
            costs,
            now);
        planRepository.AddProposal(proposal);
        foreach (var cost in proposal.Costs)
            planRepository.AddCost(cost);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return FinancingPlanMapper.ToProposalSummary(plan, proposal, simulator);
    }
}
