using FluentValidation;
using Microsoft.Extensions.Options;
using Salary360.Application.Settings;

namespace Salary360.Application.Financing.Commands;

public sealed class AddFinancingProposalCommandValidator : AbstractValidator<AddFinancingProposalCommand>
{
    public AddFinancingProposalCommandValidator(IOptions<FinancingSettings> financingOptions)
    {
        RuleFor(x => x.PlanId).NotEmpty().WithErrorCode("required");

        FinancingCommandRules.ApplyProposalShared(
            this,
            x => x.Institution,
            x => x.AmortizationSystem,
            x => x.RateKind,
            x => x.RatePercent,
            x => x.InsurancePercentPerMonth,
            x => x.MonthlyFee,
            x => x.Notes,
            x => x.Costs,
            financingOptions.Value);
    }
}
