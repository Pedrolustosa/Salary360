using Microsoft.EntityFrameworkCore;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;

namespace Salary360.Infrastructure.Persistence;

public sealed class FinancialProfileRepository(AppDbContext context) : IFinancialProfileRepository
{
    public Task<FinancialProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => context.FinancialProfiles.FirstOrDefaultAsync(profile => profile.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<CategoryBudgetGroup>> ListGroupsAsync(
        Guid userId, CancellationToken cancellationToken = default)
        => await context.CategoryBudgetGroups
            .AsNoTracking()
            .Where(group => group.UserId == userId)
            .OrderBy(group => group.CategoryId)
            .ToListAsync(cancellationToken);

    public void Add(FinancialProfile profile) => context.FinancialProfiles.Add(profile);

    public void Remove(FinancialProfile profile) => context.FinancialProfiles.Remove(profile);

    public async Task ReplaceGroupsAsync(
        Guid userId,
        IReadOnlyList<CategoryBudgetGroup> groups,
        CancellationToken cancellationToken = default)
    {
        var existing = await context.CategoryBudgetGroups
            .Where(group => group.UserId == userId)
            .ToListAsync(cancellationToken);
        context.CategoryBudgetGroups.RemoveRange(existing);
        context.CategoryBudgetGroups.AddRange(groups);
    }
}
