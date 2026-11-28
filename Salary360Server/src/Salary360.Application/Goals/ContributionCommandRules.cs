using System.Linq.Expressions;
using FluentValidation;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Goals;

public static class ContributionCommandRules
{
    public static void ApplyShared<T>(
        AbstractValidator<T> validator,
        Expression<Func<T, Guid>> goalId,
        Expression<Func<T, ContributionKind>> kind,
        Expression<Func<T, decimal>> amount,
        Expression<Func<T, int>> year,
        Expression<Func<T, int>> month,
        Expression<Func<T, string?>> note,
        TimeProvider time)
    {
        validator.RuleFor(goalId).NotEmpty().WithErrorCode("required");

        validator.RuleFor(kind)
            .Must(GoalValidation.IsValidKind)
            .WithErrorCode("invalid_kind");

        validator.RuleFor(amount)
            .GreaterThan(0)
            .WithErrorCode("must_be_positive")
            .LessThanOrEqualTo(GoalContribution.MaxAmount)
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
                return !GoalCompetence.IsFuture(yearValue, monthValue, time);
            })
            .WithErrorCode("future_competence");

        validator.RuleFor(note)
            .MaximumLength(GoalContribution.MaxNoteLength)
            .WithErrorCode("max_length")
            .When(instance => note.Compile()(instance) is not null);
    }
}
