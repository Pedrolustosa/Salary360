using FluentValidation;

namespace Salary360.Application.Goals.Queries;

public sealed class GetGoalQueryValidator : AbstractValidator<GetGoalQuery>
{
    public GetGoalQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithErrorCode("required");
    }
}
