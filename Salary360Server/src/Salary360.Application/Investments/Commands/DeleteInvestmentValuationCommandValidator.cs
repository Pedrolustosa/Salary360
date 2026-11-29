using FluentValidation;

namespace Salary360.Application.Investments.Commands;

public sealed class DeleteInvestmentValuationCommandValidator : AbstractValidator<DeleteInvestmentValuationCommand>
{
    public DeleteInvestmentValuationCommandValidator()
    {
        RuleFor(x => x.InvestmentId).NotEmpty().WithErrorCode("required");
        RuleFor(x => x.ValuationId).NotEmpty().WithErrorCode("required");
    }
}
