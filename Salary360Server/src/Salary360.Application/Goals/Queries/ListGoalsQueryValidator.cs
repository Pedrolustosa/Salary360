using FluentValidation;

namespace Salary360.Application.Goals.Queries;

public sealed class ListGoalsQueryValidator : AbstractValidator<ListGoalsQuery>
{
    public ListGoalsQueryValidator()
    {
        RuleFor(x => x.Status).IsInEnum().WithErrorCode("invalid");
        RuleFor(x => x.Type).IsInEnum().When(x => x.Type.HasValue).WithErrorCode("invalid_goal_type");
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithErrorCode("invalid");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 50).WithErrorCode("invalid");
    }
}
