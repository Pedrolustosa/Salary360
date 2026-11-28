using FluentValidation;

namespace Salary360.Application.Financing.Commands;

public sealed class ContractFinancingPlanCommandValidator : AbstractValidator<ContractFinancingPlanCommand>
{
    public ContractFinancingPlanCommandValidator()
    {
        RuleFor(x => x.PlanId).NotEmpty().WithErrorCode("required");
        RuleFor(x => x.ProposalId).NotEmpty().WithErrorCode("required");
        RuleFor(x => x.FirstInstallmentYear)
            .InclusiveBetween(1900, 2100).WithErrorCode("invalid_year");
        RuleFor(x => x.FirstInstallmentMonth)
            .InclusiveBetween(1, 12).WithErrorCode("invalid_month");
    }
}
