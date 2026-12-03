using FluentValidation;

namespace Salary360.Application.Alerts.Queries;

public sealed class ListAlertsQueryValidator : AbstractValidator<ListAlertsQuery>
{
    public ListAlertsQueryValidator()
    {
        RuleFor(query => query.Page).GreaterThanOrEqualTo(1).WithErrorCode("invalid_page");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 50).WithErrorCode("invalid_page_size");
    }
}