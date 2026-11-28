using FluentValidation;

namespace Salary360.Application.Goals.Commands;

public sealed class SetGoalArchivedCommandValidator : AbstractValidator<SetGoalArchivedCommand>
{
    public SetGoalArchivedCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithErrorCode("required");
    }
}
