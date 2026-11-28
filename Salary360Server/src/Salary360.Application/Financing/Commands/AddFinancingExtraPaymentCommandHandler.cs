using Salary360.Application.Common.Exceptions;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Common;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Financing.Commands;

public sealed class AddFinancingExtraPaymentCommandHandler(
    IFinancingPlanRepository planRepository,
    IFinancingSimulator simulator,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<AddFinancingExtraPaymentCommand, FinancingExtraPaymentDto>
{
    public async Task<FinancingExtraPaymentDto> HandleAsync(
        AddFinancingExtraPaymentCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var plan = await planRepository.GetByIdForUserAsync(request.PlanId, userId, cancellationToken)
            ?? throw new NotFoundException("FinancingPlan", request.PlanId, "plan_not_found");

        var proposal = plan.GetContractedProposal();
        var existingExtras = FinancingProposalSimulation.ToExtraInputs(plan.ExtraPayments);
        var summary = FinancingProposalSimulation.Simulate(
            simulator,
            plan,
            proposal,
            existingExtras,
            plan.FirstInstallmentYear,
            plan.FirstInstallmentMonth);

        var row = summary.Schedule.Schedule.FirstOrDefault(item =>
            item.Year == request.Year && item.Month == request.Month)
            ?? throw new DomainException("Extra amortization is outside the term.", "extra_outside_term");

        var opening = Money.Round(row.ClosingBalance + row.Amortization + row.ExtraAmount);
        var capacity = Money.Round(opening - row.Amortization);
        var proposedTotal = Money.Round(row.ExtraAmount + request.Amount);
        if (proposedTotal > capacity)
            throw new DomainException("Extra amortization exceeds balance.", "extra_exceeds_balance");

        var now = time.GetUtcNow().UtcDateTime;
        var extra = plan.AddExtraPayment(request.Year, request.Month, request.Amount, request.Effect, now);
        planRepository.AddExtraPayment(extra);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return FinancingPlanMapper.ToExtra(extra);
    }
}
