using FluentValidation;
using Salary360.Application.Dashboard;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardCashFlowQueryValidator : AbstractValidator<GetDashboardCashFlowQuery>
{
    public GetDashboardCashFlowQueryValidator(TimeProvider time)
    {
        DashboardCompetenceRules.ApplyYearMonth(this, query => query.EndYear, query => query.EndMonth, time);

        RuleFor(query => query.Months)
            .InclusiveBetween(1, 24)
            .WithErrorCode("invalid_range");
    }
}