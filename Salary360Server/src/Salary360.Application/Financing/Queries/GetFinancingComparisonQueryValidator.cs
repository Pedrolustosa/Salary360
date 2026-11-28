using FluentValidation;
using Microsoft.Extensions.Options;
using Salary360.Application.Settings;

namespace Salary360.Application.Financing.Queries;

public sealed class GetFinancingComparisonQueryValidator : AbstractValidator<GetFinancingComparisonQuery>
{
    public GetFinancingComparisonQueryValidator(IOptions<FinancingSettings> financingOptions)
    {
        var maxPoints = financingOptions.Value.MaxScenarioPoints;

        RuleFor(x => x.PlanId).NotEmpty().WithErrorCode("required");

        RuleFor(x => x.MinPercent)
            .GreaterThanOrEqualTo(0m).WithErrorCode("must_be_non_negative")
            .LessThanOrEqualTo(100m).WithErrorCode("invalid_scenario_range");

        RuleFor(x => x.MaxPercent)
            .GreaterThanOrEqualTo(0m).WithErrorCode("must_be_non_negative")
            .LessThanOrEqualTo(100m).WithErrorCode("invalid_scenario_range")
            .GreaterThanOrEqualTo(x => x.MinPercent).WithErrorCode("invalid_scenario_range");

        RuleFor(x => x.StepPercent)
            .GreaterThan(0m).WithErrorCode("must_be_positive");

        RuleFor(x => x)
            .Must(query =>
            {
                if (query.StepPercent <= 0m)
                    return true;

                var span = query.MaxPercent - query.MinPercent;
                var points = (int)Math.Floor(span / query.StepPercent) + 1;
                return points <= maxPoints;
            })
            .WithErrorCode("too_many_scenario_points");
    }
}
