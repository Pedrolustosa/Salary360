using FluentValidation;
using Salary360.Application.Dashboard;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardExpensesByCategoryQueryValidator : AbstractValidator<GetDashboardExpensesByCategoryQuery>
{
    public GetDashboardExpensesByCategoryQueryValidator(TimeProvider time)
    {
        DashboardCompetenceRules.ApplyYearMonth(this, query => query.Year, query => query.Month, time);

        RuleFor(query => query.Top)
            .InclusiveBetween(1, 10)
            .WithErrorCode("invalid_limit");
    }
}