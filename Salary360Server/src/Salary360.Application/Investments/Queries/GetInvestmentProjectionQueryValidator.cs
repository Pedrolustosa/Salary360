using FluentValidation;
using Salary360.Domain.Entities;

namespace Salary360.Application.Investments.Queries;

public sealed class GetInvestmentProjectionQueryValidator : AbstractValidator<GetInvestmentProjectionQuery>
{
    public GetInvestmentProjectionQueryValidator()
    {
        RuleFor(x => x.InvestmentId)
            .NotEmpty()
            .When(x => x.InvestmentId.HasValue)
            .WithErrorCode("required");

        RuleFor(x => x.MonthlyContribution)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode("must_be_non_negative")
            .LessThanOrEqualTo(InvestmentMovement.MaxAmount)
            .WithErrorCode("must_be_non_negative")
            .When(x => x.MonthlyContribution.HasValue);

        RuleFor(x => x.AnnualRatePercent)
            .InclusiveBetween(InvestmentLimits.MinAnnualRatePercent, InvestmentLimits.MaxAnnualRatePercent)
            .WithErrorCode("invalid_rate");

        RuleFor(x => x.HorizonMonths)
            .InclusiveBetween(1, InvestmentLimits.MaxHorizonMonths)
            .WithErrorCode("invalid_horizon");
    }
}
