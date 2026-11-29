using FluentValidation;

namespace Salary360.Application.Investments.Queries;

public sealed class ListInvestmentMovementsQueryValidator : AbstractValidator<ListInvestmentMovementsQuery>
{
    public ListInvestmentMovementsQueryValidator()
    {
        RuleFor(x => x.InvestmentId).NotEmpty().WithErrorCode("required");
        RuleFor(x => x.Kind).IsInEnum().When(x => x.Kind.HasValue).WithErrorCode("invalid_kind");
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithErrorCode("invalid");
        RuleFor(x => x.PageSize).InclusiveBetween(1, InvestmentLimits.MaxPageSize).WithErrorCode("invalid");
    }
}
