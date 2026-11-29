using FluentValidation;

namespace Salary360.Application.Investments.Commands;

public sealed class UpdateInvestmentMovementCommandValidator : AbstractValidator<UpdateInvestmentMovementCommand>
{
    public UpdateInvestmentMovementCommandValidator(TimeProvider time)
    {
        RuleFor(x => x.MovementId).NotEmpty().WithErrorCode("required");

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
