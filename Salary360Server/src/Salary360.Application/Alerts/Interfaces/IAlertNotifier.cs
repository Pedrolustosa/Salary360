using Salary360.Domain.Entities;

namespace Salary360.Application.Alerts.Interfaces;

public interface IAlertNotifier
{
    Task NotifyAsync(Guid userId, IReadOnlyList<UserAlert> alertsToNotify, CancellationToken cancellationToken = default);
}