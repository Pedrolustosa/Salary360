using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
using Salary360.Infrastructure.Alerts;

namespace Salary360.UnitTests.Infrastructure;

public sealed class AlertDigestEligibilityTests
{
    private static readonly DateTime Today = new(2026, 11, 20, 15, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly TodayDate = DateOnly.FromDateTime(Today);

    [Fact]
    public void SelectEligible_IncludesTodayUnreadAtOrAboveMinimum()
    {
        var warning = Alert(AlertSeverity.Warning, Today, read: false);
        var info = Alert(AlertSeverity.Info, Today, read: false);
        var yesterday = Alert(AlertSeverity.Critical, Today.AddDays(-1), read: false);

        var eligible = AlertDigestSender.SelectEligibleAlerts([warning, info, yesterday], TodayDate, AlertSeverity.Warning);

        Assert.Equal([warning], eligible);
    }

    [Fact]
    public void SelectEligible_IncludesNotifiedToday_EvenWhenCreatedEarlier()
    {
        var alert = Alert(AlertSeverity.Critical, Today.AddDays(-2), read: true);
        alert.MarkNotified(Today);

        var eligible = AlertDigestSender.SelectEligibleAlerts([alert], TodayDate, AlertSeverity.Warning);

        Assert.Equal([alert], eligible);
    }

    private static UserAlert Alert(AlertSeverity severity, DateTime createdAtUtc, bool read)
    {
        var alert = UserAlert.Create(
            Guid.NewGuid(),
            "expenses_overdue",
            AlertCategory.Expenses,
            severity,
            Guid.NewGuid().ToString("N"),
            "{}",
            2026,
            11,
            createdAtUtc);
        if (read)
            alert.MarkRead(createdAtUtc);
        return alert;
    }
}
