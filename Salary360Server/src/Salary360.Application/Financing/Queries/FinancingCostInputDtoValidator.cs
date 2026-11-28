using FluentValidation;
using Salary360.Application.Financing.Dtos;

namespace Salary360.Application.Financing.Queries;

public sealed class FinancingCostInputDtoValidator : AbstractValidator<FinancingCostInputDto>
{
    public FinancingCostInputDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithErrorCode("required")
            .MaximumLength(100).WithErrorCode("max_length");

        RuleFor(x => x.Amount)
            .GreaterThan(0m).WithErrorCode("must_be_positive");
    }
}
