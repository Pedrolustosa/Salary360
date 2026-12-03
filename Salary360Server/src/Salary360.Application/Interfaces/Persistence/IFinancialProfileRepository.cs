using Salary360.Domain.Entities;

namespace Salary360.Application.Interfaces.Persistence;

public interface IFinancialProfileRepository
{
    Task<FinancialProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CategoryBudgetGroup>> ListGroupsAsync(Guid userId, CancellationToken cancellationToken = default);

    void Add(FinancialProfile profile);

    void Remove(FinancialProfile profile);

    Task ReplaceGroupsAsync(
        Guid userId,
        IReadOnlyList<CategoryBudgetGroup> groups,
        CancellationToken cancellationToken = default);
}
