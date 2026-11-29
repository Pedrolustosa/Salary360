using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Interfaces.Persistence;

public interface IInvestmentRepository
{
    Task<Investment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Investment?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);

    Task<int> CountForUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<bool> ExistsWithNameAsync(
        Guid userId,
        string name,
        Guid? excludingId,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Investment> Items, int Total)> ListAsync(
        Guid userId,
        bool? isArchived,
        InvestmentType? type,
        IReadOnlyList<InvestmentType>? typesInClass,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Investment>> ListActiveLinkableAsync(
        Guid userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Investment>> ListForPortfolioAsync(
        Guid userId, bool includeArchived, CancellationToken cancellationToken = default);

    Task<Dictionary<Guid, string>> GetNamesByIdsAsync(
        Guid userId, IEnumerable<Guid> ids, CancellationToken cancellationToken = default);

    void Add(Investment investment);

    void AddMovement(InvestmentMovement movement);

    void AddValuation(InvestmentValuation valuation);

    void Remove(Investment investment);

    void RemoveValuation(InvestmentValuation valuation);
}
