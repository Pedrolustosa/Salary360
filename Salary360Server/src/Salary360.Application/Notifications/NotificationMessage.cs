using Salary360.Application.Alerts;
using Salary360.Domain.Entities;

namespace Salary360.Application.Notifications;

public sealed record NotificationMessage(
    Guid Id,
    string Type,
    string Title,
    string Message,
    DateTime CreatedAtUtc,
    Guid? AlertId = null,
    string? Code = null,
    string? Severity = null,
    IReadOnlyDictionary<string, object>? Params = null,
    int? Count = null)
{
    public static NotificationMessage Create(string type, string title, string message, DateTime createdAtUtc)
        => new(Guid.NewGuid(), type, title, message, createdAtUtc);

    public static NotificationMessage ForAlert(UserAlert alert, DateTime createdAtUtc)
        => new(
            Guid.NewGuid(),
            "alert.created",
            "Alert",
            alert.Code,
            createdAtUtc,
            alert.Id,
            alert.Code,
            alert.Severity.ToString(),
            AlertParamsJson.Deserialize(alert.ParamsJson));

    public static NotificationMessage CreateSummary(int count, DateTime createdAtUtc)
        => new(
            Guid.NewGuid(),
            "alert.summary",
            "Alerts",
            "Multiple alerts",
            createdAtUtc,
            Count: count);
}