using Salary360.Application.Alerts.Dtos;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Domain.Enums;

namespace Salary360.Application.Alerts.Commands;

public sealed record SaveAlertPreferencesCommand(
    bool InAppEnabled,
    bool EmailEnabled,
    AlertSeverity MinimumEmailSeverity,
    AlertCategories EnabledCategories,
    int DueReminderLeadDays,
    string Language) : ICommand<AlertPreferencesDto>;