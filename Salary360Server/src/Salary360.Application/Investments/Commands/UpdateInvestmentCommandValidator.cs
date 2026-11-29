using FluentValidation;

namespace Salary360.Application.Investments.Commands;

public sealed class UpdateInvestmentCommandValidator : AbstractValidator<UpdateInvestmentCommand>
{
    public UpdateInvestmentCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithErrorCode("required");

        InvestmentCommandRules.ApplyShared(
            this,
            x => x.Name,
            x => x.Type,
            x => x.Institution,
            x => x.ColorKey,
            x => x.IconKey,
            x => x.Notes);
    }
}
