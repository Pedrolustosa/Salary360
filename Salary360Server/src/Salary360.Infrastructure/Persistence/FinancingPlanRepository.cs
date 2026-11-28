using Microsoft.EntityFrameworkCore;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Infrastructure.Persistence;

public sealed class FinancingPlanRepository(AppDbContext context) : IFinancingPlanRepository
{
    public Task<FinancingPlan?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
        => context.FinancingPlans
            .Include(plan => plan.Proposals)
            .ThenInclude(proposal => proposal.Costs)
            .Include(plan => plan.ExtraPayments)
            .FirstOrDefaultAsync(plan => plan.Id == id && plan.UserId == userId, cancellationToken);

    public Task<int> CountForUserAsync(Guid userId, CancellationToken cancellationToken = default)
        => context.FinancingPlans.CountAsync(plan => plan.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<FinancingPlan>> ListForUserAsync(
        Guid userId,
        FinancingPlanStatus? status,
        CancellationToken cancellationToken = default)
    {
        var query = context.FinancingPlans
            .AsNoTracking()
            .Include(plan => plan.Proposals)
            .ThenInclude(proposal => proposal.Costs)
            .Include(plan => plan.ExtraPayments)
            .Where(plan => plan.UserId == userId);

        if (status.HasValue)
            query = query.Where(plan => plan.Status == status.Value);

        return await query
            .OrderByDescending(plan => plan.UpdatedAtUtc)
            .ThenBy(plan => plan.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FinancingPlan>> ListContractedForUserAsync(
        Guid userId, CancellationToken cancellationToken = default)
        => await context.FinancingPlans
            .AsNoTracking()
            .Include(plan => plan.Proposals)
            .ThenInclude(proposal => proposal.Costs)
            .Include(plan => plan.ExtraPayments)
            .Where(plan => plan.UserId == userId && plan.Status == FinancingPlanStatus.Contracted)
            .OrderBy(plan => plan.Name)
            .ToListAsync(cancellationToken);

    public void Add(FinancingPlan plan) => context.FinancingPlans.Add(plan);

    public void AddProposal(FinancingProposal proposal) => context.FinancingProposals.Add(proposal);

    public void AddExtraPayment(FinancingExtraPayment extraPayment)
        => context.FinancingExtraPayments.Add(extraPayment);

    public void AddCost(FinancingCost cost) => context.FinancingCosts.Add(cost);

    public void RemoveCost(FinancingCost cost) => context.FinancingCosts.Remove(cost);

    public void Remove(FinancingPlan plan) => context.FinancingPlans.Remove(plan);
}
