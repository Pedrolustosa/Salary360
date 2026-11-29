using FluentValidation;

namespace Salary360.Application.Investments.Commands;

public sealed class AddInvestmentMovementCommandValidator : AbstractValidator<AddInvestmentMovementCommand>
{
    public AddInvestmentMovementCommandValidator(TimeProvider time)
    {
        MovementCommandRules.ApplyShared(
            this,
            x => x.InvestmentId,
            x => x.Kind,
            x => x.Amount,
            x => x.Year,
            x => x.Month,
            x => x.Note,
            time);
    }
}
