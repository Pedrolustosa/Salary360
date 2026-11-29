using FluentValidation;

namespace Salary360.Application.Investments.Commands;

public sealed class DeleteInvestmentMovementCommandValidator : AbstractValidator<DeleteInvestmentMovementCommand>
{
    public DeleteInvestmentMovementCommandValidator()
    {
        RuleFor(x => x.InvestmentId).NotEmpty().WithErrorCode("required");
        RuleFor(x => x.MovementId).NotEmpty().WithErrorCode("required");
    }
}
