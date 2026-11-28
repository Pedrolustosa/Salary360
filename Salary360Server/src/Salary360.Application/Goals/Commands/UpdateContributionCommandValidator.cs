using FluentValidation;

namespace Salary360.Application.Goals.Commands;

public sealed class UpdateContributionCommandValidator : AbstractValidator<UpdateContributionCommand>
{
    public UpdateContributionCommandValidator(TimeProvider time)
    {
        RuleFor(x => x.ContributionId).NotEmpty().WithErrorCode("required");

        ContributionCommandRules.ApplyShared(
            this,
            x => x.GoalId,
            x => x.Kind,
            x => x.Amount,
            x => x.Year,
            x => x.Month,
            x => x.Note,
            time);
    }
}
