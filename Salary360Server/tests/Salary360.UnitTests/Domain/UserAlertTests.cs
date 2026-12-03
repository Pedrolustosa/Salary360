using Salary360.Domain.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Domain;

public sealed class UserAlertTests
{
    private static readonly DateTime Now = new(2026, 11, 20, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void DeriveStatus_RespectsLifecycle()
    {
        var alert = Create();

        Assert.Equal(AlertStatus.Active, alert.DeriveStatus(Now));

        alert.MarkRead(Now);
        Assert.Equal(AlertStatus.Active, alert.DeriveStatus(Now));

        alert.Snooze(3, Now);
        Assert.Equal(AlertStatus.Snoozed, alert.DeriveStatus(Now.AddHours(1)));
        Assert.Equal(AlertStatus.Active, alert.DeriveStatus(Now.AddDays(4)));

        alert.Dismiss(Now);
        Assert.Equal(AlertStatus.Dismissed, alert.DeriveStatus(Now));

        var resolved = Create();
        resolved.Resolve(Now);
        Assert.Equal(AlertStatus.Resolved, resolved.DeriveStatus(Now));
    }

    [Fact]
    public void UpdateCondition_IncreasedSeverity_ReturnsTrue()
    {
        var alert = Create();
        var increased = alert.UpdateCondition("{}", AlertSeverity.Critical, Now);
        Assert.True(increased);
        Assert.Equal(AlertSeverity.Critical, alert.Severity);
    }

    [Fact]
    public void Snooze_RejectsNonPositiveDays()
    {
        var alert = Create();
        Assert.Throws<DomainException>(() => alert.Snooze(0, Now));
    }

    [Fact]
    public void Restore_ClearsDismissed()
    {
        var alert = Create();
        alert.Dismiss(Now);
        alert.Restore(Now);
        Assert.Null(alert.DismissedAtUtc);
    }

  [Fact]
    public void Reopen_ClearsResolvedAndRead()
    {
        var alert = Create();
        alert.MarkRead(Now);
        alert.Resolve(Now);
        alert.Reopen(Now.AddHours(1));
        Assert.Null(alert.ResolvedAtUtc);
        Assert.Null(alert.ReadAtUtc);
    }

    private static UserAlert Create()
        => UserAlert.Create(
            Guid.NewGuid(),
            "allocation_missing",
            AlertCategory.Allocation,
            AlertSeverity.Warning,
            "allocation_missing:2026-11",
            "{}",
            2026,
            11,
            Now);
}