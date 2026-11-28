using System.Linq.Expressions;
using FluentValidation;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Goals;

public static class GoalCommandRules
{
    public static void ApplyShared<T>(
        AbstractValidator<T> validator,
        Expression<Func<T, string>> name,
        Expression<Func<T, GoalType>> type,
        Expression<Func<T, decimal>> targetAmount,
        Expression<Func<T, decimal>> initialAmount,
        Expression<Func<T, int>> deadlineYear,
        Expression<Func<T, int>> deadlineMonth,
        Expression<Func<T, CategoryColor>> colorKey,
        Expression<Func<T, CategoryIcon>> iconKey,
        Expression<Func<T, string?>> notes,
        TimeProvider time,
        bool requireDeadlineNotInPast)
    {
        validator.RuleFor(name)
            .Must(value => !string.IsNullOrWhiteSpace(value))
            .WithErrorCode("required")
            .MaximumLength(Goal.MaxNameLength)
            .WithErrorCode("max_length");

        validator.RuleFor(type)
            .Must(GoalValidation.IsValidType)
            .WithErrorCode("invalid_goal_type");

        validator.RuleFor(targetAmount)
            .GreaterThan(0)
            .WithErrorCode("must_be_positive")
            .LessThanOrEqualTo(Goal.MaxAmount)
            .WithErrorCode("must_be_positive");

        validator.RuleFor(initialAmount)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode("must_be_positive")
            .LessThanOrEqualTo(Goal.MaxAmount)
            .WithErrorCode("must_be_positive");

        validator.RuleFor(deadlineYear)
            .InclusiveBetween(1900, 2100)
            .WithErrorCode("invalid_year");

        validator.RuleFor(deadlineMonth)
            .InclusiveBetween(1, 12)
            .WithErrorCode("invalid_month");

        if (requireDeadlineNotInPast)
        {
            validator.RuleFor(x => x)
                .Must(instance =>
                {
                    var yearValue = deadlineYear.Compile()(instance);
                    var monthValue = deadlineMonth.Compile()(instance);
                    return GoalValidation.IsDeadlineNotInPast(yearValue, monthValue, time);
                })
                .WithErrorCode("deadline_in_past");
        }

        validator.RuleFor(x => x)
            .Must(instance =>
            {
                var yearValue = deadlineYear.Compile()(instance);
                var monthValue = deadlineMonth.Compile()(instance);
                return GoalValidation.IsDeadlineWithinLimit(yearValue, monthValue, time);
            })
            .WithErrorCode("deadline_too_far");

        validator.RuleFor(colorKey)
            .Must(GoalValidation.IsValidColor)
            .WithErrorCode("invalid_color");

        validator.RuleFor(iconKey)
            .Must(GoalValidation.IsValidIcon)
            .WithErrorCode("invalid_icon");

        validator.RuleFor(notes)
            .MaximumLength(Goal.MaxNotesLength)
            .WithErrorCode("max_length")
            .When(instance => notes.Compile()(instance) is not null);
    }
}
