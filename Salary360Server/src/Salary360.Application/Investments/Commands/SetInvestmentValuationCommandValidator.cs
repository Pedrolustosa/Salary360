using FluentValidation;
using Salary360.Application.Common;
using Salary360.Domain.Entities;

namespace Salary360.Application.Investments.Commands;

public sealed class SetInvestmentValuationCommandValidator : AbstractValidator<SetInvestmentValuationCommand>
{
    public SetInvestmentValuationCommandValidator(TimeProvider time)
    {
        RuleFor(x => x.InvestmentId).NotEmpty().WithErrorCode("required");

        RuleFor(x => x.Year)
            .InclusiveBetween(1900, 2100)
            .WithErrorCode("invalid_year");

        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12)
            .WithErrorCode("invalid_month");

        RuleFor(x => x)
            .Must(command => !Competence.IsFuture(command.Year, command.Month, time))
            .WithErrorCode("future_competence");

        RuleFor(x => x.MarketValue)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode("must_be_non_negative")
            .LessThanOrEqualTo(InvestmentValuation.MaxAmount)
            .WithErrorCode("must_be_non_negative");
    }
}
