using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Requests.Alerts;

public sealed record SaveAlertPreferencesRequest(
    bool InAppEnabled,
    bool EmailEnabled,
    AlertSeverity MinimumEmailSeverity,
    AlertCategories EnabledCategories,
    int DueReminderLeadDays,
    string Language);