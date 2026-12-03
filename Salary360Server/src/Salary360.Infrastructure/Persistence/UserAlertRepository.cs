using Microsoft.EntityFrameworkCore;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Infrastructure.Persistence;

public sealed class UserAlertRepository(AppDbContext context) : IUserAlertRepository
{
    public Task<UserAlert?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
        => context.UserAlerts.FirstOrDefaultAsync(
            alert => alert.Id == id && alert.UserId == userId, cancellationToken);

    public Task<UserAlert?> GetByReferenceKeyAsync(
        Guid userId, string referenceKey, CancellationToken cancellationToken = default)
        => context.UserAlerts.FirstOrDefaultAsync(
            alert => alert.UserId == userId && alert.ReferenceKey == referenceKey, cancellationToken);

    public async Task<IReadOnlyList<UserAlert>> ListByUserAsync(
        Guid userId, CancellationToken cancellationToken = default)
        => await context.UserAlerts
            .Where(alert => alert.UserId == userId)
            .ToListAsync(cancellationToken);

    public async Task<(IReadOnlyList<UserAlert> Items, int Total)> ListFilteredAsync(
        Guid userId,
        AlertStatus? status,
        AlertCategory? category,
        AlertSeverity? severity,
        bool? unreadOnly,
        DateTime nowUtc,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.UserAlerts.AsNoTracking().Where(alert => alert.UserId == userId);

        if (category.HasValue)
            query = query.Where(alert => alert.Category == category.Value);

        if (severity.HasValue)
            query = query.Where(alert => alert.Severity == severity.Value);

        if (status.HasValue)
            query = ApplyStatusFilter(query, status.Value, nowUtc);

        if (unreadOnly == true)
            query = query.Where(alert => alert.ReadAtUtc == null);

        var materialized = await query.ToListAsync(cancellationToken);
        var filtered = materialized
            .Where(alert => !status.HasValue || alert.DeriveStatus(nowUtc) == status.Value)
            .Where(alert => unreadOnly != true || alert.ReadAtUtc is null)
            .OrderByDescending(alert => alert.Severity)
            .ThenByDescending(alert => alert.UpdatedAtUtc)
            .ToList();

        var total = filtered.Count;
        var items = filtered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return (items, total);
    }

    public Task<int> CountUnresolvedAsync(Guid userId, CancellationToken cancellationToken = default)
        => context.UserAlerts.CountAsync(
            alert => alert.UserId == userId
                       && alert.ResolvedAtUtc == null
                       && alert.DismissedAtUtc == null,
            cancellationToken);

    public async Task MarkAllReadAsync(Guid userId, DateTime nowUtc, CancellationToken cancellationToken = default)
    {
        var alerts = await context.UserAlerts
            .Where(alert => alert.UserId == userId && alert.ReadAtUtc == null && alert.ResolvedAtUtc == null)
            .ToListAsync(cancellationToken);

        foreach (var alert in alerts)
            alert.MarkRead(nowUtc);
    }

    public void Add(UserAlert alert) => context.UserAlerts.Add(alert);

    public Task<int> DeleteOldClosedAsync(DateTime cutoffUtc, CancellationToken cancellationToken = default)
        => context.UserAlerts
            .Where(alert =>
                (alert.ResolvedAtUtc != null || alert.DismissedAtUtc != null)
                && (alert.ResolvedAtUtc ?? alert.DismissedAtUtc ?? alert.UpdatedAtUtc) < cutoffUtc)
            .ExecuteDeleteAsync(cancellationToken);

    private static IQueryable<UserAlert> ApplyStatusFilter(
        IQueryable<UserAlert> query, AlertStatus status, DateTime nowUtc)
        => status switch
        {
            AlertStatus.Resolved => query.Where(alert => alert.ResolvedAtUtc != null),
            AlertStatus.Dismissed => query.Where(alert => alert.DismissedAtUtc != null && alert.ResolvedAtUtc == null),
            AlertStatus.Snoozed => query.Where(alert =>
                alert.ResolvedAtUtc == null
                && alert.DismissedAtUtc == null
                && alert.SnoozedUntilUtc != null
                && alert.SnoozedUntilUtc > nowUtc),
            _ => query.Where(alert =>
                alert.ResolvedAtUtc == null
                && alert.DismissedAtUtc == null
                && (alert.SnoozedUntilUtc == null || alert.SnoozedUntilUtc <= nowUtc))
        };
}