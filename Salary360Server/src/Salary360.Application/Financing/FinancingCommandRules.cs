using System.Linq.Expressions;
using FluentValidation;
using FluentValidation.Results;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Settings;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing;

public static class FinancingCommandRules
{
    public static void ApplyPlanShared<T>(
        AbstractValidator<T> validator,
        Expression<Func<T, string>> name,
        Expression<Func<T, FinancedAssetType>> assetType,
        Expression<Func<T, decimal>> assetValue,
        Expression<Func<T, decimal>> downPayment,
        Expression<Func<T, int>> termMonths,
        Expression<Func<T, string?>> notes,
        FinancingSettings settings)
    {
        validator.RuleFor(name)
            .NotEmpty().WithErrorCode("required")
            .MaximumLength(FinancingPlan.MaxNameLength).WithErrorCode("max_length");

        validator.RuleFor(assetType)
            .IsInEnum().WithErrorCode("invalid_asset_type");

        validator.RuleFor(assetValue)
            .GreaterThan(0m).WithErrorCode("must_be_positive")
            .LessThanOrEqualTo(FinancingPlan.MaxAmount).WithErrorCode("must_be_positive");

        validator.RuleFor(downPayment)
            .GreaterThanOrEqualTo(0m).WithErrorCode("must_be_non_negative");

        validator.RuleFor(x => x)
            .Must(instance => downPayment.Compile()(instance) < assetValue.Compile()(instance))
            .WithErrorCode("down_payment_exceeds_value")
            .WithMessage("Down payment exceeds asset value.");

        validator.RuleFor(termMonths)
            .GreaterThanOrEqualTo(1).WithErrorCode("invalid_term");

        validator.RuleFor(x => x)
            .Must(instance =>
            {
                var term = termMonths.Compile()(instance);
                var type = assetType.Compile()(instance);
                var maxForType = settings.GetProfile(type).MaxTermMonths;
                return term <= Math.Min(480, maxForType);
            })
            .WithErrorCode("term_exceeds_limit")
            .WithMessage("Term exceeds the allowed limit.");

        validator.RuleFor(notes)
            .MaximumLength(FinancingPlan.MaxNotesLength).WithErrorCode("max_length")
            .When(instance => notes.Compile()(instance) is not null);
    }

    public static void ApplyProposalShared<T>(
        AbstractValidator<T> validator,
        Expression<Func<T, string>> institution,
        Expression<Func<T, AmortizationSystem>> system,
        Expression<Func<T, RateKind>> rateKind,
        Expression<Func<T, decimal>> ratePercent,
        Expression<Func<T, decimal>> insurance,
        Expression<Func<T, decimal>> monthlyFee,
        Expression<Func<T, string?>> notes,
        Expression<Func<T, IReadOnlyList<FinancingCostInputDto>>> costs,
        FinancingSettings settings)
    {
        validator.RuleFor(institution)
            .NotEmpty().WithErrorCode("required")
            .MaximumLength(FinancingProposal.MaxInstitutionLength).WithErrorCode("max_length");

        validator.RuleFor(system)
            .IsInEnum().WithErrorCode("invalid_system");

        validator.RuleFor(rateKind)
            .IsInEnum().WithErrorCode("invalid_rate_kind");

        validator.RuleFor(ratePercent)
            .GreaterThan(0m).WithErrorCode("must_be_positive");

        validator.RuleFor(x => x)
            .Must(instance =>
            {
                var rate = ratePercent.Compile()(instance);
                var kind = rateKind.Compile()(instance);
                return kind == RateKind.Monthly
                    ? rate <= settings.MaxMonthlyRatePercent
                    : rate <= settings.MaxAnnualRatePercent;
            })
            .WithErrorCode("rate_out_of_range")
            .WithMessage("Rate is out of range.");

        validator.RuleFor(insurance)
            .GreaterThanOrEqualTo(0m).WithErrorCode("must_be_non_negative")
            .LessThanOrEqualTo(settings.MaxInsurancePercentPerMonth)
            .WithErrorCode("rate_out_of_range");

        validator.RuleFor(monthlyFee)
            .GreaterThanOrEqualTo(0m).WithErrorCode("must_be_non_negative");

        validator.RuleFor(notes)
            .MaximumLength(FinancingProposal.MaxNotesLength).WithErrorCode("max_length")
            .When(instance => notes.Compile()(instance) is not null);

        validator.RuleFor(costs)
            .Must(list => list.Count <= settings.MaxCostsPerProposal)
            .WithErrorCode("too_many_costs");

        validator.RuleFor(x => x)
            .Custom((instance, context) =>
            {
                var list = costs.Compile()(instance);
                for (var index = 0; index < list.Count; index++)
                {
                    var cost = list[index];
                    if (string.IsNullOrWhiteSpace(cost.Name))
                    {
                        context.AddFailure(new ValidationFailure($"Costs[{index}].Name", "Name is required.")
                        {
                            ErrorCode = "required"
                        });
                    }
                    else if (cost.Name.Trim().Length > FinancingCost.MaxNameLength)
                    {
                        context.AddFailure(new ValidationFailure($"Costs[{index}].Name", "Name is too long.")
                        {
                            ErrorCode = "max_length"
                        });
                    }

                    if (cost.Amount <= 0m)
                    {
                        context.AddFailure(new ValidationFailure($"Costs[{index}].Amount", "Amount must be positive.")
                        {
                            ErrorCode = "must_be_positive"
                        });
                    }
                }
            });
    }
}
