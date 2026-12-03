using FluentValidation;

namespace Salary360.Application.Alerts.Commands;

public sealed class DismissAlertCommandValidator : AbstractValidator<DismissAlertCommand>
{
    public DismissAlertCommandValidator()
    {
        RuleFor(command => command.AlertId).NotEmpty().WithErrorCode("required");
    }
}
