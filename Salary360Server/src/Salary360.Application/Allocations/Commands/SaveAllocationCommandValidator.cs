using FluentValidation;
using Salary360.Application.Allocations.Dtos;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Allocations.Commands;

public sealed class SaveAllocationCommandValidator : AbstractValidator<SaveAllocationCommand>
{
    public SaveAllocationCommandValidator()
    {
        RuleFor(x => x.Year)
            .InclusiveBetween(1900, 2100)
            .WithErrorCode("invalid_year");

        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12)
            .WithErrorCode("invalid_month");

        RuleFor(x => x.Lines)
            .Must(lines => lines.Count <= SalaryAllocation.MaxLines)
            .WithErrorCode("too_many_lines");

        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(x => x.Name)
                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithErrorCode("required")
                .MaximumLength(AllocationLine.MaxNameLength)
                .WithErrorCode("max_length");

            line.RuleFor(x => x.Type)
                .IsInEnum()
                .WithErrorCode("invalid");

            line.RuleFor(x => x.Amount)
                .GreaterThan(0)
                .WithErrorCode("must_be_positive")
                .LessThanOrEqualTo(AllocationLine.MaxAmount)
                .WithErrorCode("must_be_positive");

            line.RuleFor(x => x)
                .Must(x => x.Type != AllocationLineType.Investment || x.GoalId is null)
                .WithErrorCode("link_requires_reserve");

            line.RuleFor(x => x)
                .Must(x => x.Type != AllocationLineType.Reserve || x.InvestmentId is null)
                .WithErrorCode("link_requires_investment");
        });
    }
}

