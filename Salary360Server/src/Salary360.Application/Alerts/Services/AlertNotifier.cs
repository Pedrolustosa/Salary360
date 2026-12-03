using Microsoft.Extensions.Options;
using Salary360.Application.Alerts.Interfaces;
using Salary360.Application.Interfaces.Notifications;
using Salary360.Application.Notifications;
using Salary360.Application.Settings;
using Salary360.Domain.Entities;

namespace Salary360.Application.Alerts.Services;

public sealed class AlertNotifier(
    INotificationPublisher publisher,
    IOptions<AlertsSettings> settings,
    TimeProvider time) : IAlertNotifier
{
    public async Task NotifyAsync(
        Guid userId, IReadOnlyList<UserAlert> alertsToNotify, CancellationToken cancellationToken = default)
    {
        if (alertsToNotify.Count == 0)
            return;

        var now = time.GetUtcNow().UtcDateTime;
        var max = settings.Value.MaxNotificationsPerRun;

        if (alertsToNotify.Count > max)
        {
            var summary = NotificationMessage.CreateSummary(alertsToNotify.Count, now);
            await publisher.SendToUserAsync(userId, summary, cancellationToken);
            return;
        }

        foreach (var alert in alertsToNotify)
        {
            var notification = NotificationMessage.ForAlert(alert, now);
            await publisher.SendToUserAsync(userId, notification, cancellationToken);
            alert.MarkNotified(now);
        }
    }
}