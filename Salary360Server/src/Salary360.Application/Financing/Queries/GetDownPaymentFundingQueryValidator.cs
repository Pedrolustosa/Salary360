using FluentValidation;

namespace Salary360.Application.Financing.Queries;

public sealed class GetDownPaymentFundingQueryValidator : AbstractValidator<GetDownPaymentFundingQuery>
{
    public GetDownPaymentFundingQueryValidator()
    {
        RuleFor(x => x.PlanId).NotEmpty().WithErrorCode("required");
    }
}
