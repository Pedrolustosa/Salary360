using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Alerts;

public sealed record AlertPreferencesResponse(
    bool InAppEnabled,
    bool EmailEnabled,
    AlertSeverity MinimumEmailSeverity,
    AlertCategories EnabledCategories,
    int DueReminderLeadDays,
    string Language);