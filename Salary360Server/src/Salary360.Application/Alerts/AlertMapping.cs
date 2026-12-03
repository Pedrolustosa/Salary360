using Salary360.Application.Alerts.Dtos;
using Salary360.Domain.Entities;

namespace Salary360.Application.Alerts;

public static class AlertMapping
{
    public static AlertDto ToDto(this UserAlert alert, DateTime nowUtc)
    {
        var status = alert.DeriveStatus(nowUtc);
        var isUnread = alert.ReadAtUtc is null && status is Domain.Enums.AlertStatus.Active or Domain.Enums.AlertStatus.Snoozed;
        return new AlertDto(
            alert.Id,
            alert.Code,
            alert.Category,
            alert.Severity,
            status,
            AlertParamsJson.Deserialize(alert.ParamsJson),
            alert.CompetenceYear,
            alert.CompetenceMonth,
            DateTime.SpecifyKind(alert.CreatedAtUtc, DateTimeKind.Utc),
            DateTime.SpecifyKind(alert.UpdatedAtUtc, DateTimeKind.Utc),
            alert.ReadAtUtc is null ? null : DateTime.SpecifyKind(alert.ReadAtUtc.Value, DateTimeKind.Utc),
            alert.SnoozedUntilUtc is null ? null : DateTime.SpecifyKind(alert.SnoozedUntilUtc.Value, DateTimeKind.Utc),
            alert.DismissedAtUtc is null ? null : DateTime.SpecifyKind(alert.DismissedAtUtc.Value, DateTimeKind.Utc),
            alert.ResolvedAtUtc is null ? null : DateTime.SpecifyKind(alert.ResolvedAtUtc.Value, DateTimeKind.Utc),
            isUnread);
    }

    public static AlertPreferencesDto ToDto(this AlertPreference preference)
        => new(
            preference.InAppEnabled,
            preference.EmailEnabled,
            preference.MinimumEmailSeverity,
            preference.EnabledCategories,
            preference.DueReminderLeadDays,
            preference.Language);
}