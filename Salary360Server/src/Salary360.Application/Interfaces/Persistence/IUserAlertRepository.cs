using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Interfaces.Persistence;

public interface IUserAlertRepository
{
    Task<UserAlert?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);

    Task<UserAlert?> GetByReferenceKeyAsync(
        Guid userId, string referenceKey, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserAlert>> ListByUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<UserAlert> Items, int Total)> ListFilteredAsync(
        Guid userId,
        AlertStatus? status,
        AlertCategory? category,
        AlertSeverity? severity,
        bool? unreadOnly,
        DateTime nowUtc,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<int> CountUnresolvedAsync(Guid userId, CancellationToken cancellationToken = default);

    Task MarkAllReadAsync(Guid userId, DateTime nowUtc, CancellationToken cancellationToken = default);

    void Add(UserAlert alert);

    Task<int> DeleteOldClosedAsync(DateTime cutoffUtc, CancellationToken cancellationToken = default);
}