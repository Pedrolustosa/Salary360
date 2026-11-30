using FluentValidation;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardUpcomingQueryValidator : AbstractValidator<GetDashboardUpcomingQuery>
{
    public GetDashboardUpcomingQueryValidator()
        => RuleFor(query => query.Days).InclusiveBetween(1, 31).WithErrorCode("invalid_range");
}