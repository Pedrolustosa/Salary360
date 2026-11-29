using FluentValidation;

namespace Salary360.Application.Investments.Queries;

public sealed class GetInvestmentQueryValidator : AbstractValidator<GetInvestmentQuery>
{
    public GetInvestmentQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithErrorCode("required");
    }
}
