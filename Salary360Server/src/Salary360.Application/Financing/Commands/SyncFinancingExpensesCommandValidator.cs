using FluentValidation;

namespace Salary360.Application.Financing.Commands;

public sealed class SyncFinancingExpensesCommandValidator : AbstractValidator<SyncFinancingExpensesCommand>
{
    public SyncFinancingExpensesCommandValidator()
    {
        RuleFor(x => x.PlanId).NotEmpty().WithErrorCode("required");
    }
}
