using FluentValidation;
using Salary360.Domain.Entities;

namespace Salary360.Application.Financing.Commands;

public sealed class AddFinancingExtraPaymentCommandValidator : AbstractValidator<AddFinancingExtraPaymentCommand>
{
    public AddFinancingExtraPaymentCommandValidator(TimeProvider time)
    {
        RuleFor(x => x.PlanId).NotEmpty().WithErrorCode("required");
        RuleFor(x => x.Year).InclusiveBetween(1900, 2100).WithErrorCode("invalid_year");
        RuleFor(x => x.Month).InclusiveBetween(1, 12).WithErrorCode("invalid_month");
        RuleFor(x => x.Amount)
            .GreaterThan(0m).WithErrorCode("must_be_positive")
            .LessThanOrEqualTo(FinancingExtraPayment.MaxAmount).WithErrorCode("must_be_positive");
        RuleFor(x => x.Effect).IsInEnum().WithErrorCode("invalid_extra_effect");

        RuleFor(x => x)
            .Must(command =>
            {
                var now = time.GetUtcNow();
                var competence = new DateOnly(command.Year, command.Month, 1);
                var current = new DateOnly(now.Year, now.Month, 1);
                return competence <= current;
            })
            .WithErrorCode("extra_in_future")
            .WithMessage("Extra payment competence cannot be in the future.");
    }
}
