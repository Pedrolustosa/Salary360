using FluentValidation;

namespace Salary360.Application.Investments.Commands;

public sealed class CreateInvestmentCommandValidator : AbstractValidator<CreateInvestmentCommand>
{
    public CreateInvestmentCommandValidator()
    {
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
