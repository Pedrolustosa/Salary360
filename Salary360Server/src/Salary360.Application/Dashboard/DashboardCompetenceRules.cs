using System.Linq.Expressions;
using FluentValidation;
using Salary360.Application.Common;
using Salary360.Domain.Entities;
using ApplicationCompetence = Salary360.Application.SalaryIntelligence.Competence;

namespace Salary360.Application.Dashboard;

public static class DashboardCompetenceRules
{
    public static int MaxYear(TimeProvider time)
    {
        var (year, month) = Competence.Current(time);
        return new ApplicationCompetence(year, month).AddMonths(Expense.MaxFutureMonths).Year;
    }

    public static void ApplyYearMonth<T>(
        AbstractValidator<T> validator,
        Expression<Func<T, int>> yearSelector,
        Expression<Func<T, int>> monthSelector,
        TimeProvider time)
    {
        var maxYear = MaxYear(time);
        validator.RuleFor(yearSelector)
            .InclusiveBetween(1900, maxYear)
            .WithErrorCode("invalid_year");
        validator.RuleFor(monthSelector)
            .InclusiveBetween(1, 12)
            .WithErrorCode("invalid_month");
    }
}