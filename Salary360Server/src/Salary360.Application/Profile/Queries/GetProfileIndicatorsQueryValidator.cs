using FluentValidation;

namespace Salary360.Application.Profile.Queries;

public sealed class GetProfileIndicatorsQueryValidator : AbstractValidator<GetProfileIndicatorsQuery>
{
    public GetProfileIndicatorsQueryValidator()
    {
        When(query => query.Year.HasValue || query.Month.HasValue, () =>
        {
            RuleFor(query => query.Year).NotNull().WithErrorCode("out_of_range");
            RuleFor(query => query.Month).NotNull().WithErrorCode("out_of_range");
            RuleFor(query => query.Year)
                .InclusiveBetween(1900, 2100)
                .When(query => query.Year.HasValue)
                .WithErrorCode("out_of_range");
            RuleFor(query => query.Month)
                .InclusiveBetween(1, 12)
                .When(query => query.Month.HasValue)
                .WithErrorCode("out_of_range");
        });
    }
}
