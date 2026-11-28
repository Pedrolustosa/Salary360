using FluentValidation;

namespace Salary360.Application.Financing.Commands;

public sealed class DeleteFinancingProposalCommandValidator : AbstractValidator<DeleteFinancingProposalCommand>
{
    public DeleteFinancingProposalCommandValidator()
    {
        RuleFor(x => x.PlanId).NotEmpty().WithErrorCode("required");
        RuleFor(x => x.ProposalId).NotEmpty().WithErrorCode("required");
    }
}
