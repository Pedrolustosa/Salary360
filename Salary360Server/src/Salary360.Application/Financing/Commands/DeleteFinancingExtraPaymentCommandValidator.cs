using FluentValidation;

namespace Salary360.Application.Financing.Commands;

public sealed class DeleteFinancingExtraPaymentCommandValidator : AbstractValidator<DeleteFinancingExtraPaymentCommand>
{
    public DeleteFinancingExtraPaymentCommandValidator()
    {
        RuleFor(x => x.PlanId).NotEmpty().WithErrorCode("required");
        RuleFor(x => x.ExtraPaymentId).NotEmpty().WithErrorCode("required");
    }
}
