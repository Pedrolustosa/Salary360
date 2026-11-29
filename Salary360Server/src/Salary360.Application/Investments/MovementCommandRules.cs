using System.Linq.Expressions;
using FluentValidation;
using Salary360.Application.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Investments;

public static class MovementCommandRules
{
    public static void ApplyShared<T>(
        AbstractValidator<T> validator,
        Expression<Func<T, Guid>> investmentId,
        Expression<Func<T, MovementKind>> kind,
        Expression<Func<T, decimal>> amount,
        Expression<Func<T, int>> year,
        Expression<Func<T, int>> month,
        Expression<Func<T, string?>> note,
        TimeProvider time)
    {
        validator.RuleFor(investmentId).NotEmpty().WithErrorCode("required");

        validator.RuleFor(kind)
            .Must(InvestmentValidation.IsValidKind)
            .WithErrorCode("invalid_kind");

        validator.RuleFor(amount)
            .GreaterThan(0)
            .WithErrorCode("must_be_positive")
            .LessThanOrEqualTo(InvestmentMovement.MaxAmount)
            .WithErrorCode("must_be_positive");

        validator.RuleFor(year)
            .InclusiveBetween(1900, 2100)
            .WithErrorCode("invalid_year");

        validator.RuleFor(month)
            .InclusiveBetween(1, 12)
            .WithErrorCode("invalid_month");

        validator.RuleFor(x => x)
            .Must(instance =>
            {
                var yearValue = year.Compile()(instance);
                var monthValue = month.Compile()(instance);
                return !Competence.IsFuture(yearValue, monthValue, time);
            })
            .WithErrorCode("future_competence");

        validator.RuleFor(note)
            .MaximumLength(InvestmentMovement.MaxNoteLength)
            .WithErrorCode("max_length")
            .When(instance => note.Compile()(instance) is not null);
    }
}
