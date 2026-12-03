using FluentValidation;

namespace Salary360.Application.Alerts.Commands;

public sealed class RestoreAlertCommandValidator : AbstractValidator<RestoreAlertCommand>
{
    public RestoreAlertCommandValidator()
    {
        RuleFor(command => command.AlertId).NotEmpty().WithErrorCode("required");
    }
}
