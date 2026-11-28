using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Interfaces.Persistence;

public interface IGoalRepository
{
    Task<Goal?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Goal?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);

    Task<int> CountForUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Goal> Items, int Total)> ListAsync(
        Guid userId,
        bool? isArchived,
        bool? isCompleted,
        GoalType? type,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Goal>> ListActiveLinkableAsync(
        Guid userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Goal>> ListActiveForOverviewAsync(
        Guid userId, CancellationToken cancellationToken = default);

    Task<Dictionary<Guid, string>> GetNamesByIdsAsync(
        Guid userId, IEnumerable<Guid> ids, CancellationToken cancellationToken = default);

    void Add(Goal goal);

    void AddContribution(GoalContribution contribution);

    void Remove(Goal goal);
}
