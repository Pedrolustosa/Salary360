using FluentValidation;

namespace Salary360.Application.Alerts.Commands;

public sealed class MarkAlertReadCommandValidator : AbstractValidator<MarkAlertReadCommand>
{
    public MarkAlertReadCommandValidator()
    {
        RuleFor(command => command.AlertId).NotEmpty().WithErrorCode("required");
    }
}
