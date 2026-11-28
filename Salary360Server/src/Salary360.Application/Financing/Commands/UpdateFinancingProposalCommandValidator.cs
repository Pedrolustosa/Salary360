using FluentValidation;
using Microsoft.Extensions.Options;
using Salary360.Application.Settings;

namespace Salary360.Application.Financing.Commands;

public sealed class UpdateFinancingProposalCommandValidator : AbstractValidator<UpdateFinancingProposalCommand>
{
    public UpdateFinancingProposalCommandValidator(IOptions<FinancingSettings> financingOptions)
    {
        RuleFor(x => x.PlanId).NotEmpty().WithErrorCode("required");
        RuleFor(x => x.ProposalId).NotEmpty().WithErrorCode("required");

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
