using FluentValidation;

namespace Salary360.Application.Investments.Commands;

public sealed class SetInvestmentArchivedCommandValidator : AbstractValidator<SetInvestmentArchivedCommand>
{
    public SetInvestmentArchivedCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithErrorCode("required");
    }
}
