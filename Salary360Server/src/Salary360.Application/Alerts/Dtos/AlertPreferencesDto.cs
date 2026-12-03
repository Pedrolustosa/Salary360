using Salary360.Domain.Enums;

namespace Salary360.Application.Alerts.Dtos;

public sealed record AlertPreferencesDto(
    bool InAppEnabled,
    bool EmailEnabled,
    AlertSeverity MinimumEmailSeverity,
    AlertCategories EnabledCategories,
    int DueReminderLeadDays,
    string Language);