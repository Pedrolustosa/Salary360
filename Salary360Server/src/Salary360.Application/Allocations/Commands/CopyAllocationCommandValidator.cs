using FluentValidation;

namespace Salary360.Application.Allocations.Commands;

public sealed class CopyAllocationCommandValidator : AbstractValidator<CopyAllocationCommand>
{
    public CopyAllocationCommandValidator()
    {
        RuleFor(x => x.FromYear).InclusiveBetween(1900, 2100).WithErrorCode("invalid_year");
        RuleFor(x => x.FromMonth).InclusiveBetween(1, 12).WithErrorCode("invalid_month");
        RuleFor(x => x.ToYear).InclusiveBetween(1900, 2100).WithErrorCode("invalid_year");
        RuleFor(x => x.ToMonth).InclusiveBetween(1, 12).WithErrorCode("invalid_month");
    }
}
