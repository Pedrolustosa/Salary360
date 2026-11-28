using Salary360.Application.Common.Exceptions;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Financing.Commands;

public sealed class ContractFinancingPlanCommandHandler(
    IFinancingPlanRepository planRepository,
    IFinancingSimulator simulator,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<ContractFinancingPlanCommand, FinancingPlanDetailDto>
{
    public async Task<FinancingPlanDetailDto> HandleAsync(
        ContractFinancingPlanCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var plan = await planRepository.GetByIdForUserAsync(request.PlanId, userId, cancellationToken)
            ?? throw new NotFoundException("FinancingPlan", request.PlanId, "plan_not_found");

        plan.Contract(
            request.ProposalId,
            request.FirstInstallmentYear,
            request.FirstInstallmentMonth,
            time.GetUtcNow().UtcDateTime);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return FinancingPlanMapper.ToDetail(plan, simulator);
    }
}
