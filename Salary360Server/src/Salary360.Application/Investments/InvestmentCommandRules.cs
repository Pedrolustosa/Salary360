using System.Linq.Expressions;
using FluentValidation;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Investments;

public static class InvestmentCommandRules
{
    public static void ApplyShared<T>(
        AbstractValidator<T> validator,
        Expression<Func<T, string>> name,
        Expression<Func<T, InvestmentType>> type,
        Expression<Func<T, string?>> institution,
        Expression<Func<T, CategoryColor>> colorKey,
        Expression<Func<T, CategoryIcon>> iconKey,
        Expression<Func<T, string?>> notes)
    {
        validator.RuleFor(name)
            .Must(value => !string.IsNullOrWhiteSpace(value))
            .WithErrorCode("required")
            .MaximumLength(Investment.MaxNameLength)
            .WithErrorCode("max_length");

        validator.RuleFor(type)
            .Must(InvestmentValidation.IsValidType)
            .WithErrorCode("invalid_investment_type");

        validator.RuleFor(institution)
            .MaximumLength(Investment.MaxInstitutionLength)
            .WithErrorCode("max_length")
            .When(instance => institution.Compile()(instance) is not null);

        validator.RuleFor(colorKey)
            .Must(InvestmentValidation.IsValidColor)
            .WithErrorCode("invalid_color");

        validator.RuleFor(iconKey)
            .Must(InvestmentValidation.IsValidIcon)
            .WithErrorCode("invalid_icon");

        validator.RuleFor(notes)
            .MaximumLength(Investment.MaxNotesLength)
            .WithErrorCode("max_length")
            .When(instance => notes.Compile()(instance) is not null);
    }
}
