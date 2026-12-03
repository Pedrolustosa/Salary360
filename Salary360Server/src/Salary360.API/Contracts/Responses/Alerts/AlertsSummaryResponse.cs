namespace Salary360.API.Contracts.Responses.Alerts;

public sealed record AlertsSummaryResponse(
    int ActiveCount,
    int UnreadCount,
    int CriticalCount,
    int WarningCount,
    int SnoozedCount);