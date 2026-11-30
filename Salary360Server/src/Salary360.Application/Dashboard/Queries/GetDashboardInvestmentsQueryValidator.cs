using FluentValidation;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardInvestmentsQueryValidator : AbstractValidator<GetDashboardInvestmentsQuery>
{
    public GetDashboardInvestmentsQueryValidator()
    {
    }
}