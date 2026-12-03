using FluentValidation;
using Salary360.Domain.Enums;

namespace Salary360.Application.Alerts.Commands;

public sealed class SaveAlertPreferencesCommandValidator : AbstractValidator<SaveAlertPreferencesCommand>
{
    private static readonly string[] AllowedLanguages = ["pt-BR", "en-US", "es-ES"];

    public SaveAlertPreferencesCommandValidator()
    {
        RuleFor(command => command.DueReminderLeadDays)
            .InclusiveBetween(1, 15)
            .WithErrorCode("invalid_lead_days");
        RuleFor(command => command.Language)
            .Must(language => AllowedLanguages.Contains(language))
            .WithErrorCode("invalid_language");
        RuleFor(command => command.MinimumEmailSeverity).IsInEnum().WithErrorCode("invalid_severity");
        RuleFor(command => command.EnabledCategories)
            .Must(categories => (categories & ~AlertCategories.All) == 0)
            .WithErrorCode("invalid_category");
    }
}