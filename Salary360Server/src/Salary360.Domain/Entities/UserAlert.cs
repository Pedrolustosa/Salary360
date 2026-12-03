using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Domain.Entities;

public sealed class UserAlert : AggregateRoot
{
    public const int MaxCodeLength = 100;
    public const int MaxReferenceKeyLength = 200;

    private UserAlert()
    {
    }

    public Guid UserId { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public AlertCategory Category { get; private set; }

    public AlertSeverity Severity { get; private set; }

    public string ReferenceKey { get; private set; } = string.Empty;

    public string ParamsJson { get; private set; } = "{}";

    public int? CompetenceYear { get; private set; }

    public int? CompetenceMonth { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public DateTime? ReadAtUtc { get; private set; }

    public DateTime? SnoozedUntilUtc { get; private set; }

    public DateTime? DismissedAtUtc { get; private set; }

    public DateTime? ResolvedAtUtc { get; private set; }

    public DateTime? LastNotifiedAtUtc { get; private set; }

    public static UserAlert Create(
        Guid userId,
        string code,
        AlertCategory category,
        AlertSeverity severity,
        string referenceKey,
        string paramsJson,
        int? competenceYear,
        int? competenceMonth,
        DateTime now)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("Alert code is required.", "required");
        if (code.Length > MaxCodeLength)
            throw new DomainException("Alert code is too long.", "invalid_code");
        if (string.IsNullOrWhiteSpace(referenceKey))
            throw new DomainException("Reference key is required.", "required");
        if (referenceKey.Length > MaxReferenceKeyLength)
            throw new DomainException("Reference key is too long.", "invalid_reference_key");

        return new UserAlert
        {
            UserId = userId,
            Code = code.Trim(),
            Category = category,
            Severity = severity,
            ReferenceKey = referenceKey.Trim(),
            ParamsJson = string.IsNullOrWhiteSpace(paramsJson) ? "{}" : paramsJson,
            CompetenceYear = competenceYear,
            CompetenceMonth = competenceMonth,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }

    public bool UpdateCondition(string paramsJson, AlertSeverity severity, DateTime now)
    {
        var increased = severity > Severity;
        ParamsJson = string.IsNullOrWhiteSpace(paramsJson) ? "{}" : paramsJson;
        Severity = severity;
        UpdatedAtUtc = now;
        return increased;
    }

    public void MarkRead(DateTime now)
    {
        ReadAtUtc = now;
        UpdatedAtUtc = now;
    }

    public void MarkUnread(DateTime now)
    {
        ReadAtUtc = null;
        UpdatedAtUtc = now;
    }

    public void Dismiss(DateTime now)
    {
        DismissedAtUtc = now;
        SnoozedUntilUtc = null;
        UpdatedAtUtc = now;
    }

    public void Restore(DateTime now)
    {
        if (DismissedAtUtc is null)
            return;
        DismissedAtUtc = null;
        UpdatedAtUtc = now;
    }

    public void Snooze(int days, DateTime now)
    {
        if (days <= 0)
            throw new DomainException("Snooze days must be positive.", "invalid_snooze_days");
        DismissedAtUtc = null;
        SnoozedUntilUtc = now.AddDays(days);
        UpdatedAtUtc = now;
    }

    public void Resolve(DateTime now)
    {
        ResolvedAtUtc = now;
        SnoozedUntilUtc = null;
        UpdatedAtUtc = now;
    }

    public void Reopen(DateTime now)
    {
        ResolvedAtUtc = null;
        ReadAtUtc = null;
        UpdatedAtUtc = now;
    }

    public void MarkNotified(DateTime now)
    {
        LastNotifiedAtUtc = now;
        UpdatedAtUtc = now;
    }

    public AlertStatus DeriveStatus(DateTime now)
    {
        if (ResolvedAtUtc is not null)
            return AlertStatus.Resolved;
        if (DismissedAtUtc is not null)
            return AlertStatus.Dismissed;
        if (SnoozedUntilUtc is not null && SnoozedUntilUtc > now)
            return AlertStatus.Snoozed;
        return AlertStatus.Active;
    }
}