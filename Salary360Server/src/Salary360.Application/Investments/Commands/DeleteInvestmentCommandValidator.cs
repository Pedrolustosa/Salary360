using FluentValidation;

namespace Salary360.Application.Investments.Commands;

public sealed class DeleteInvestmentCommandValidator : AbstractValidator<DeleteInvestmentCommand>
{
    public DeleteInvestmentCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithErrorCode("required");
    }
}
