using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;

namespace Salary360.Application.Financing.Queries;

public sealed class ListFinancingPlansQueryHandler(
    IFinancingPlanRepository planRepository,
    ICurrentUser currentUser) : IQueryHandler<ListFinancingPlansQuery, IReadOnlyList<FinancingPlanListItemDto>>
{
    public async Task<IReadOnlyList<FinancingPlanListItemDto>> HandleAsync(
        ListFinancingPlansQuery request, CancellationToken cancellationToken = default)
    {
        var plans = await planRepository.ListForUserAsync(
            currentUser.GetUserId(), request.Status, cancellationToken);
        return plans.Select(FinancingPlanMapper.ToListItem).ToList();
    }
}
