using FluentValidation;

namespace Salary360.Application.Dashboard.Queries;

public sealed class GetDashboardGoalsQueryValidator : AbstractValidator<GetDashboardGoalsQuery>
{
    public GetDashboardGoalsQueryValidator()
        => RuleFor(query => query.Limit).InclusiveBetween(1, 10).WithErrorCode("invalid_limit");
}