using FluentValidation;
using Salary360.Application.Financing.Dtos;

namespace Salary360.Application.Financing.Queries;

public sealed class FinancingExtraPaymentInputDtoValidator : AbstractValidator<FinancingExtraPaymentInputDto>
{
    public FinancingExtraPaymentInputDtoValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0m).WithErrorCode("must_be_positive");

        RuleFor(x => x.Effect)
            .IsInEnum().WithErrorCode("invalid_extra_effect");

        RuleFor(x => x)
            .Must(HasTiming)
            .WithErrorCode("required")
            .WithMessage("Extra amortization timing is required.");

        RuleFor(x => x.OffsetMonths!)
            .GreaterThan(0).WithErrorCode("extra_outside_term")
            .When(x => x.OffsetMonths is not null);

        RuleFor(x => x.Month!)
            .InclusiveBetween(1, 12).WithErrorCode("invalid_month")
            .When(x => x.Month is not null);

        RuleFor(x => x.Year!)
            .InclusiveBetween(1900, 2100).WithErrorCode("invalid_year")
            .When(x => x.Year is not null);
    }

    private static bool HasTiming(FinancingExtraPaymentInputDto extra)
        => extra.OffsetMonths is not null
           || (extra.Year is not null && extra.Month is not null);
}
