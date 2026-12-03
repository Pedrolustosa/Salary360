using FluentValidation;

namespace Salary360.Application.Alerts.Commands;

public sealed class SnoozeAlertCommandValidator : AbstractValidator<SnoozeAlertCommand>
{
    private static readonly int[] AllowedDays = [1, 3, 7, 30];

    public SnoozeAlertCommandValidator()
    {
        RuleFor(command => command.AlertId).NotEmpty().WithErrorCode("required");
        RuleFor(command => command.Days)
            .Must(days => AllowedDays.Contains(days))
            .WithErrorCode("invalid_snooze_days");
    }
}