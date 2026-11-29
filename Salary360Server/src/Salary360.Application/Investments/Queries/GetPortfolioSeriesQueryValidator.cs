using FluentValidation;
using Salary360.Application.Common;

namespace Salary360.Application.Investments.Queries;

public sealed class GetPortfolioSeriesQueryValidator : AbstractValidator<GetPortfolioSeriesQuery>
{
    public GetPortfolioSeriesQueryValidator()
    {
        RuleFor(x => x.FromYear).InclusiveBetween(1900, 2100).WithErrorCode("invalid_year");
        RuleFor(x => x.ToYear).InclusiveBetween(1900, 2100).WithErrorCode("invalid_year");
        RuleFor(x => x.FromMonth).InclusiveBetween(1, 12).WithErrorCode("invalid_month");
        RuleFor(x => x.ToMonth).InclusiveBetween(1, 12).WithErrorCode("invalid_month");

        RuleFor(x => x)
            .Must(query => !Competence.IsBefore(query.ToYear, query.ToMonth, query.FromYear, query.FromMonth))
            .WithErrorCode("invalid")
            .When(HasValidBounds);

        RuleFor(x => x)
            .Must(query => Competence.MonthsBetweenInclusive(
                query.FromYear, query.FromMonth, query.ToYear, query.ToMonth) <= InvestmentLimits.MaxSeriesMonths)
            .WithErrorCode("invalid")
            .When(HasValidBounds);
    }

    private static bool HasValidBounds(GetPortfolioSeriesQuery query)
        => query.FromYear is >= 1900 and <= 2100
            && query.ToYear is >= 1900 and <= 2100
            && query.FromMonth is >= 1 and <= 12
            && query.ToMonth is >= 1 and <= 12;
}
