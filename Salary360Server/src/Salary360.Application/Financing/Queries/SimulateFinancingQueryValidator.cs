using FluentValidation;
using Microsoft.Extensions.Options;
using Salary360.Application.Settings;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Queries;

public sealed class SimulateFinancingQueryValidator : AbstractValidator<SimulateFinancingQuery>
{
    public SimulateFinancingQueryValidator(IOptions<FinancingSettings> financingOptions)
    {
        var settings = financingOptions.Value;

        RuleFor(x => x.AssetType)
            .IsInEnum().WithErrorCode("invalid_asset_type");

        RuleFor(x => x.AssetValue)
            .GreaterThan(0m).WithErrorCode("must_be_positive");

        RuleFor(x => x.DownPayment)
            .GreaterThanOrEqualTo(0m).WithErrorCode("must_be_non_negative")
            .LessThan(x => x.AssetValue).WithErrorCode("down_payment_exceeds_value");

        RuleFor(x => x)
            .Must(x => x.AssetValue - x.DownPayment
                       + x.Costs.Where(cost => cost.Financed).Sum(cost => cost.Amount) > 0m)
            .WithErrorCode("must_be_positive")
            .WithMessage("Financed amount must be positive.");

        RuleFor(x => x.TermMonths)
            .GreaterThanOrEqualTo(1).WithErrorCode("invalid_term")
            .Must((query, term) =>
            {
                var maxForType = settings.GetProfile(query.AssetType).MaxTermMonths;
                var maxAllowed = Math.Min(480, maxForType);
                return term <= maxAllowed;
            })
            .WithErrorCode("term_exceeds_limit");

        RuleFor(x => x.Systems)
            .NotEmpty().WithErrorCode("required")
            .Must(systems => systems.All(system => Enum.IsDefined(system)))
            .WithErrorCode("invalid_system")
            .Must(systems => systems.Distinct().Count() == systems.Count)
            .WithErrorCode("invalid_system");

        RuleFor(x => x.RateKind)
            .IsInEnum().WithErrorCode("invalid_rate_kind");

        RuleFor(x => x.RatePercent)
            .GreaterThan(0m).WithErrorCode("must_be_positive")
            .Must((query, rate) => query.RateKind == RateKind.Monthly
                ? rate <= settings.MaxMonthlyRatePercent
                : rate <= settings.MaxAnnualRatePercent)
            .WithErrorCode("rate_out_of_range");

        RuleFor(x => x.InsurancePercentPerMonth)
            .GreaterThanOrEqualTo(0m).WithErrorCode("must_be_non_negative")
            .LessThanOrEqualTo(x => settings.MaxInsurancePercentPerMonth)
            .WithErrorCode("rate_out_of_range");

        RuleFor(x => x.MonthlyFee)
            .GreaterThanOrEqualTo(0m).WithErrorCode("must_be_non_negative");

        RuleFor(x => x.Costs)
            .Must(costs => costs.Count <= settings.MaxCostsPerProposal)
            .WithErrorCode("too_many_costs");

        RuleForEach(x => x.Costs)
            .SetValidator(new FinancingCostInputDtoValidator());

        RuleFor(x => x.Extras)
            .Must(extras => extras.Count <= settings.MaxExtraEventsPerSimulation)
            .WithErrorCode("too_many_extras");

        RuleForEach(x => x.Extras)
            .SetValidator(new FinancingExtraPaymentInputDtoValidator());

        RuleForEach(x => x.Extras)
            .Must((query, extra) =>
            {
                if (extra.OffsetMonths is null)
                    return true;

                return extra.OffsetMonths >= 1 && extra.OffsetMonths <= query.TermMonths;
            })
            .WithErrorCode("extra_outside_term");

        RuleFor(x => x.FirstInstallmentMonth!)
            .InclusiveBetween(1, 12).WithErrorCode("invalid_month")
            .When(x => x.FirstInstallmentMonth is not null);

        RuleFor(x => x.FirstInstallmentYear!)
            .InclusiveBetween(1900, 2100).WithErrorCode("invalid_year")
            .When(x => x.FirstInstallmentYear is not null);

        RuleFor(x => x)
            .Must(query =>
            {
                var hasYear = query.FirstInstallmentYear is not null;
                var hasMonth = query.FirstInstallmentMonth is not null;
                return hasYear == hasMonth;
            })
            .WithErrorCode("required")
            .WithMessage("First installment year and month must be provided together.");

        RuleFor(x => x)
            .Must(query =>
            {
                var datedExtras = query.Extras.Where(extra => extra.Year is not null || extra.Month is not null);
                if (!datedExtras.Any())
                    return true;

                return query.FirstInstallmentYear is not null && query.FirstInstallmentMonth is not null;
            })
            .WithErrorCode("required")
            .WithMessage("First installment competence is required when extras use year/month.");
    }
}
