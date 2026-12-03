using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Alerts;

public sealed record AlertResponse(
    Guid Id,
    string Code,
    AlertCategory Category,
    AlertSeverity Severity,
    AlertStatus Status,
    IReadOnlyDictionary<string, object> Params,
    int? CompetenceYear,
    int? CompetenceMonth,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    DateTime? ReadAtUtc,
    DateTime? SnoozedUntilUtc,
    DateTime? DismissedAtUtc,
    DateTime? ResolvedAtUtc,
    bool IsUnread);