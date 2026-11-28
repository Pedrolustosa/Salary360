using FluentValidation;

namespace Salary360.Application.Goals.Commands;

public sealed class CreateGoalCommandValidator : AbstractValidator<CreateGoalCommand>
{
    public CreateGoalCommandValidator(TimeProvider time)
    {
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
            requireDeadlineNotInPast: true);
    }
}
