using Microsoft.Extensions.Options;
using NSubstitute;
using Salary360.Application.Alerts.Services;
using Salary360.Application.Interfaces.Notifications;
using Salary360.Application.Notifications;
using Salary360.Application.Settings;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Alerts;

public sealed class AlertNotifierTests
{
    private static readonly DateTime Now = new(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task NotifyAsync_SendsOnlyIndividual_WhenAtMostFive()
    {
        var publisher = Substitute.For<INotificationPublisher>();
        var notifier = CreateNotifier(publisher, max: 5);
        var alerts = CreateAlerts(3, AlertSeverity.Warning);

        await notifier.NotifyAsync(Guid.NewGuid(), alerts);

        await publisher.Received(3).SendToUserAsync(Arg.Any<Guid>(), Arg.Is<NotificationMessage>(m => m.Type == "alert.created"), Arg.Any<CancellationToken>());
        Assert.All(alerts, alert => Assert.NotNull(alert.LastNotifiedAtUtc));
    }

    [Fact]
    public async Task NotifyAsync_SendsSummary_WhenMoreThanFive()
    {
        var publisher = Substitute.For<INotificationPublisher>();
        var notifier = CreateNotifier(publisher, max: 5);
        var alerts = CreateAlerts(6, AlertSeverity.Warning);

        await notifier.NotifyAsync(Guid.NewGuid(), alerts);

        await publisher.Received(1).SendToUserAsync(
            Arg.Any<Guid>(),
            Arg.Is<NotificationMessage>(message => message.Type == "alert.summary" && message.Count == 6),
            Arg.Any<CancellationToken>());
        Assert.All(alerts, alert => Assert.Null(alert.LastNotifiedAtUtc));
    }


    private static AlertNotifier CreateNotifier(INotificationPublisher publisher, int max)
    {
        var settings = Options.Create(new AlertsSettings { MaxNotificationsPerRun = max });
        var time = new FixedTimeProvider(new DateTimeOffset(Now));
        return new AlertNotifier(publisher, settings, time);
    }

    private static List<UserAlert> CreateAlerts(int count, AlertSeverity severity)
        => Enumerable.Range(0, count).Select(_ => CreateAlert(severity)).ToList();

    private static UserAlert CreateAlert(AlertSeverity severity)
        => UserAlert.Create(
            Guid.NewGuid(),
            "expenses_overdue",
            AlertCategory.Expenses,
            severity,
            Guid.NewGuid().ToString("N"),
            "{}",
            2026,
            11,
            Now);

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}