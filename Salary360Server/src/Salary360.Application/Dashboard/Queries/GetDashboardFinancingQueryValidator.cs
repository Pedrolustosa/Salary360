using FluentValidation;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardFinancingQueryValidator : AbstractValidator<GetDashboardFinancingQuery>
{
    public GetDashboardFinancingQueryValidator()
    {
    }
}