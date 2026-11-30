using FluentValidation;
using Salary360.Application.Dashboard;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardSummaryQueryValidator : AbstractValidator<GetDashboardSummaryQuery>
{
    public GetDashboardSummaryQueryValidator(TimeProvider time)
        => DashboardCompetenceRules.ApplyYearMonth(this, query => query.Year, query => query.Month, time);
}