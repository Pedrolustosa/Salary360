using FluentValidation;

namespace Salary360.Application.Financing.Queries;

public sealed class GetFinancingStatusQueryValidator : AbstractValidator<GetFinancingStatusQuery>
{
    public GetFinancingStatusQueryValidator()
    {
        RuleFor(x => x.PlanId).NotEmpty().WithErrorCode("required");
    }
}
