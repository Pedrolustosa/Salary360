using Microsoft.EntityFrameworkCore;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Infrastructure.Persistence;

public sealed class InvestmentRepository(AppDbContext context) : IInvestmentRepository
{
    public Task<Investment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => context.Investments
            .Include(investment => investment.Movements)
            .Include(investment => investment.Valuations)
            .FirstOrDefaultAsync(investment => investment.Id == id, cancellationToken);

    public Task<Investment?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
        => context.Investments
            .Include(investment => investment.Movements)
            .Include(investment => investment.Valuations)
            .FirstOrDefaultAsync(
                investment => investment.Id == id && investment.UserId == userId, cancellationToken);

    public Task<int> CountForUserAsync(Guid userId, CancellationToken cancellationToken = default)
        => context.Investments.CountAsync(investment => investment.UserId == userId, cancellationToken);

    public Task<bool> ExistsWithNameAsync(
        Guid userId,
        string name,
        Guid? excludingId,
        CancellationToken cancellationToken = default)
    {
        var normalized = name.Trim().ToLowerInvariant();
        return context.Investments.AnyAsync(
            investment => investment.UserId == userId
                && investment.Name.ToLower() == normalized
                && (excludingId == null || investment.Id != excludingId),
            cancellationToken);
    }

    public async Task<(IReadOnlyList<Investment> Items, int Total)> ListAsync(
        Guid userId,
        bool? isArchived,
        InvestmentType? type,
        IReadOnlyList<InvestmentType>? typesInClass,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.Investments
            .AsNoTracking()
            .Include(investment => investment.Movements)
            .Include(investment => investment.Valuations)
            .Where(investment => investment.UserId == userId);

        if (isArchived.HasValue)
            query = query.Where(investment => investment.IsArchived == isArchived.Value);

        if (type.HasValue)
            query = query.Where(investment => investment.Type == type.Value);
        else if (typesInClass is { Count: > 0 })
            query = query.Where(investment => typesInClass.Contains(investment.Type));

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(investment => investment.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<IReadOnlyList<Investment>> ListActiveLinkableAsync(
        Guid userId, CancellationToken cancellationToken = default)
        => await context.Investments
            .AsNoTracking()
            .Where(investment => investment.UserId == userId && !investment.IsArchived)
            .OrderBy(investment => investment.Name)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Investment>> ListForPortfolioAsync(
        Guid userId, bool includeArchived, CancellationToken cancellationToken = default)
    {
        var query = context.Investments
            .AsNoTracking()
            .Include(investment => investment.Movements)
            .Include(investment => investment.Valuations)
            .Where(investment => investment.UserId == userId);

        if (!includeArchived)
            query = query.Where(investment => !investment.IsArchived);

        return await query.OrderBy(investment => investment.Name).ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<Guid, string>> GetNamesByIdsAsync(
        Guid userId, IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0)
            return [];

        return await context.Investments
            .AsNoTracking()
            .Where(investment => investment.UserId == userId && idList.Contains(investment.Id))
            .ToDictionaryAsync(investment => investment.Id, investment => investment.Name, cancellationToken);
    }

    public void Add(Investment investment) => context.Investments.Add(investment);

    public void AddMovement(InvestmentMovement movement) => context.InvestmentMovements.Add(movement);

    public void AddValuation(InvestmentValuation valuation) => context.InvestmentValuations.Add(valuation);

    public void Remove(Investment investment) => context.Investments.Remove(investment);

    public void RemoveValuation(InvestmentValuation valuation) => context.InvestmentValuations.Remove(valuation);
}
