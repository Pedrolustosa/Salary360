using FluentValidation;

namespace Salary360.Application.Financing.Queries;

public sealed class GetFinancingScheduleQueryValidator : AbstractValidator<GetFinancingScheduleQuery>
{
    public GetFinancingScheduleQueryValidator()
    {
        RuleFor(x => x.PlanId).NotEmpty().WithErrorCode("required");
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithErrorCode("invalid_page");
        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 120).WithErrorCode("invalid_page_size");
    }
}
