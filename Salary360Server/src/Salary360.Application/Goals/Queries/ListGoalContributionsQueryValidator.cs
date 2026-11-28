using FluentValidation;

namespace Salary360.Application.Goals.Queries;

public sealed class ListGoalContributionsQueryValidator : AbstractValidator<ListGoalContributionsQuery>
{
    public ListGoalContributionsQueryValidator()
    {
        RuleFor(x => x.GoalId).NotEmpty().WithErrorCode("required");
        RuleFor(x => x.Kind).IsInEnum().When(x => x.Kind.HasValue).WithErrorCode("invalid_kind");
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithErrorCode("invalid");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 50).WithErrorCode("invalid");
    }
}
