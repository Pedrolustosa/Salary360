using FluentValidation;

namespace Salary360.Application.Financing.Commands;

public sealed class DeleteFinancingPlanCommandValidator : AbstractValidator<DeleteFinancingPlanCommand>
{
    public DeleteFinancingPlanCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithErrorCode("required");
    }
}
