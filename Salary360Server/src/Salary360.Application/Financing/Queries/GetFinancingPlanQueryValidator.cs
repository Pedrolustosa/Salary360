using FluentValidation;

namespace Salary360.Application.Financing.Queries;

public sealed class GetFinancingPlanQueryValidator : AbstractValidator<GetFinancingPlanQuery>
{
    public GetFinancingPlanQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithErrorCode("required");
    }
}
