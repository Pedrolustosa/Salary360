using FluentValidation;

namespace Salary360.Application.Investments.Queries;

public sealed class ListInvestmentsQueryValidator : AbstractValidator<ListInvestmentsQuery>
{
    public ListInvestmentsQueryValidator()
    {
        RuleFor(x => x.Status).IsInEnum().WithErrorCode("invalid");
        RuleFor(x => x.Type).IsInEnum().When(x => x.Type.HasValue).WithErrorCode("invalid_investment_type");
        RuleFor(x => x.Class).IsInEnum().When(x => x.Class.HasValue).WithErrorCode("invalid");
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithErrorCode("invalid");
        RuleFor(x => x.PageSize).InclusiveBetween(1, InvestmentLimits.MaxPageSize).WithErrorCode("invalid");
    }
}
