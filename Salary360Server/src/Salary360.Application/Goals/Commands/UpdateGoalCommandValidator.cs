using FluentValidation;

namespace Salary360.Application.Goals.Commands;

public sealed class UpdateGoalCommandValidator : AbstractValidator<UpdateGoalCommand>
{
    public UpdateGoalCommandValidator(TimeProvider time)
    {
        RuleFor(x => x.Id).NotEmpty().WithErrorCode("required");

        GoalCommandRules.ApplyShared(
            this,
            x => x.Name,
            x => x.Type,
            x => x.TargetAmount,
            x => x.InitialAmount,
            x => x.DeadlineYear,
            x => x.DeadlineMonth,
            x => x.ColorKey,
            x => x.IconKey,
            x => x.Notes,
            time,
            requireDeadlineNotInPast: false);
    }
}
