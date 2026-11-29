using FluentValidation;

namespace Salary360.Application.Investments.Queries;

public sealed class ListInvestmentValuationsQueryValidator : AbstractValidator<ListInvestmentValuationsQuery>
{
    public ListInvestmentValuationsQueryValidator()
    {
        RuleFor(x => x.InvestmentId).NotEmpty().WithErrorCode("required");
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithErrorCode("invalid");
        RuleFor(x => x.PageSize).InclusiveBetween(1, InvestmentLimits.MaxPageSize).WithErrorCode("invalid");
    }
}
