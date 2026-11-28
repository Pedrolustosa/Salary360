using FluentValidation;

namespace Salary360.Application.Goals.Commands;

public sealed class DeleteContributionCommandValidator : AbstractValidator<DeleteContributionCommand>
{
    public DeleteContributionCommandValidator()
    {
        RuleFor(x => x.GoalId).NotEmpty().WithErrorCode("required");
        RuleFor(x => x.ContributionId).NotEmpty().WithErrorCode("required");
    }
}
