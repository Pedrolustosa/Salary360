using Microsoft.EntityFrameworkCore;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Infrastructure.Persistence;

public sealed class GoalRepository(AppDbContext context) : IGoalRepository
{
    public Task<Goal?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => context.Goals
            .Include(goal => goal.Contributions)
            .FirstOrDefaultAsync(goal => goal.Id == id, cancellationToken);

    public Task<Goal?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
        => context.Goals
            .Include(goal => goal.Contributions)
            .FirstOrDefaultAsync(
                goal => goal.Id == id && goal.UserId == userId, cancellationToken);

    public Task<int> CountForUserAsync(Guid userId, CancellationToken cancellationToken = default)
        => context.Goals.CountAsync(goal => goal.UserId == userId, cancellationToken);

    public async Task<(IReadOnlyList<Goal> Items, int Total)> ListAsync(
        Guid userId,
        bool? isArchived,
        bool? isCompleted,
        GoalType? type,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.Goals
            .AsNoTracking()
            .Include(goal => goal.Contributions)
            .Where(goal => goal.UserId == userId);

        if (isArchived.HasValue)
            query = query.Where(goal => goal.IsArchived == isArchived.Value);

        if (type.HasValue)
            query = query.Where(goal => goal.Type == type.Value);

        if (isCompleted.HasValue)
            query = ApplyCompletionFilter(query, isCompleted.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(goal => goal.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<IReadOnlyList<Goal>> ListActiveLinkableAsync(
        Guid userId, CancellationToken cancellationToken = default)
        => await ApplyCompletionFilter(
                context.Goals
                    .AsNoTracking()
                    .Include(goal => goal.Contributions)
                    .Where(goal => goal.UserId == userId && !goal.IsArchived),
                completed: false)
            .OrderBy(goal => goal.Name)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Goal>> ListActiveForOverviewAsync(
        Guid userId, CancellationToken cancellationToken = default)
        => await context.Goals
            .AsNoTracking()
            .Include(goal => goal.Contributions)
            .Where(goal => goal.UserId == userId && !goal.IsArchived)
            .OrderBy(goal => goal.Name)
            .ToListAsync(cancellationToken);

    public async Task<Dictionary<Guid, string>> GetNamesByIdsAsync(
        Guid userId, IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0)
            return [];

        return await context.Goals
            .AsNoTracking()
            .Where(goal => goal.UserId == userId && idList.Contains(goal.Id))
            .ToDictionaryAsync(goal => goal.Id, goal => goal.Name, cancellationToken);
    }

    public void Add(Goal goal) => context.Goals.Add(goal);

    public void AddContribution(GoalContribution contribution) => context.GoalContributions.Add(contribution);

    public void Remove(Goal goal) => context.Goals.Remove(goal);

    private static IQueryable<Goal> ApplyCompletionFilter(IQueryable<Goal> query, bool completed)
    {
        if (completed)
        {
            return query.Where(goal =>
                goal.InitialAmount
                + goal.Contributions
                    .Where(contribution => contribution.Kind == ContributionKind.Deposit)
                    .Sum(contribution => contribution.Amount)
                - goal.Contributions
                    .Where(contribution => contribution.Kind == ContributionKind.Withdrawal)
                    .Sum(contribution => contribution.Amount)
                >= goal.TargetAmount);
        }

        return query.Where(goal =>
            goal.InitialAmount
            + goal.Contributions
                .Where(contribution => contribution.Kind == ContributionKind.Deposit)
                .Sum(contribution => contribution.Amount)
            - goal.Contributions
                .Where(contribution => contribution.Kind == ContributionKind.Withdrawal)
                .Sum(contribution => contribution.Amount)
            < goal.TargetAmount);
    }
}
