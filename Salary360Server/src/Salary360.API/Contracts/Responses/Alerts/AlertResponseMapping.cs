using Salary360.Application.Alerts.Dtos;

namespace Salary360.API.Contracts.Responses.Alerts;

public static class AlertResponseMapping
{
    public static AlertResponse ToResponse(this AlertDto dto)
        => new(
            dto.Id,
            dto.Code,
            dto.Category,
            dto.Severity,
            dto.Status,
            dto.Params,
            dto.CompetenceYear,
            dto.CompetenceMonth,
            dto.CreatedAtUtc,
            dto.UpdatedAtUtc,
            dto.ReadAtUtc,
            dto.SnoozedUntilUtc,
            dto.DismissedAtUtc,
            dto.ResolvedAtUtc,
            dto.IsUnread);

    public static PagedAlertsResponse ToResponse(this PagedAlertsDto dto)
        => new(dto.Items.Select(item => item.ToResponse()).ToList(), dto.Total, dto.Page, dto.PageSize);

    public static AlertsSummaryResponse ToResponse(this AlertsSummaryDto dto)
        => new(dto.ActiveCount, dto.UnreadCount, dto.CriticalCount, dto.WarningCount, dto.SnoozedCount);

    public static AlertPreferencesResponse ToResponse(this AlertPreferencesDto dto)
        => new(
            dto.InAppEnabled,
            dto.EmailEnabled,
            dto.MinimumEmailSeverity,
            dto.EnabledCategories,
            dto.DueReminderLeadDays,
            dto.Language);

    public static EvaluateAlertsResponse ToResponse(this EvaluateAlertsResultDto dto)
        => new(dto.Created, dto.Updated, dto.Resolved);
}