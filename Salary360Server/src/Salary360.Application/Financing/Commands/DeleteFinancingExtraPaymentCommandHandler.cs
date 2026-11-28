using Salary360.Application.Common;
using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Financing.Commands;

public sealed class DeleteFinancingExtraPaymentCommandHandler(
    IFinancingPlanRepository planRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<DeleteFinancingExtraPaymentCommand, Unit>
{
    public async Task<Unit> HandleAsync(
        DeleteFinancingExtraPaymentCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var plan = await planRepository.GetByIdForUserAsync(request.PlanId, userId, cancellationToken)
            ?? throw new NotFoundException("FinancingPlan", request.PlanId, "plan_not_found");

        plan.RemoveExtraPayment(request.ExtraPaymentId, time.GetUtcNow().UtcDateTime);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
