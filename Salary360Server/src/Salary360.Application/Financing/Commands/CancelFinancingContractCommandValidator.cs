using FluentValidation;

namespace Salary360.Application.Financing.Commands;

public sealed class CancelFinancingContractCommandValidator : AbstractValidator<CancelFinancingContractCommand>
{
    public CancelFinancingContractCommandValidator()
    {
        RuleFor(x => x.PlanId).NotEmpty().WithErrorCode("required");
    }
}
