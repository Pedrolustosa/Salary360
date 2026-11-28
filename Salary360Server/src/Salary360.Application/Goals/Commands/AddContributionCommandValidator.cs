using FluentValidation;

namespace Salary360.Application.Goals.Commands;

public sealed class AddContributionCommandValidator : AbstractValidator<AddContributionCommand>
{
    public AddContributionCommandValidator(TimeProvider time)
    {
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
