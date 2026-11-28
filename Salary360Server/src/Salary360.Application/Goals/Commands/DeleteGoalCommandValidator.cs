using FluentValidation;

namespace Salary360.Application.Goals.Commands;

public sealed class DeleteGoalCommandValidator : AbstractValidator<DeleteGoalCommand>
{
    public DeleteGoalCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithErrorCode("required");
    }
}
