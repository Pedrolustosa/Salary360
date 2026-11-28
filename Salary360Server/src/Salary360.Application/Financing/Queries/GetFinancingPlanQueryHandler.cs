using Salary360.Application.Common.Exceptions;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;

namespace Salary360.Application.Financing.Queries;

public sealed class GetFinancingPlanQueryHandler(
    IFinancingPlanRepository planRepository,
    IFinancingSimulator simulator,
    ICurrentUser currentUser) : IQueryHandler<GetFinancingPlanQuery, FinancingPlanDetailDto>
{
    public async Task<FinancingPlanDetailDto> HandleAsync(
        GetFinancingPlanQuery request, CancellationToken cancellationToken = default)
    {
        var plan = await planRepository.GetByIdForUserAsync(request.Id, currentUser.GetUserId(), cancellationToken)
            ?? throw new NotFoundException("FinancingPlan", request.Id, "plan_not_found");

        return FinancingPlanMapper.ToDetail(plan, simulator);
    }
}
