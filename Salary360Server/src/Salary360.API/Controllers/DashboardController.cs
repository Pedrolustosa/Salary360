using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Salary360.API.Contracts.Responses.Dashboard;
using Salary360.API.Filters;
using Salary360.Application.Common;
using Salary360.Application.Dashboard.Queries;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.API.Controllers;

[ApiController]
[Route("api/dashboard")]
[Tags("Dashboard")]
[Authorize]
[ServiceFilter(typeof(DashboardNoStoreFilter))]
public sealed class DashboardController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet("availability")]
    [EndpointSummary("Dashboard availability")]
    [ProducesResponseType<DashboardAvailabilityResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DashboardAvailabilityResponse>> Availability(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken cancellationToken = default)
        => Ok((await dispatcher.SendAsync(new GetDashboardAvailabilityQuery(year, month), cancellationToken)).ToResponse());

    [HttpGet("summary")]
    [Authorize(Policy = AppPermissions.Salaries.View)]
    [EndpointSummary("Dashboard summary")]
    [ProducesResponseType<DashboardSummaryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DashboardSummaryResponse>> Summary(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken cancellationToken = default)
        => Ok((await dispatcher.SendAsync(new GetDashboardSummaryQuery(year, month), cancellationToken)).ToResponse());

    [HttpGet("cash-flow")]
    [Authorize(Policy = AppPermissions.Salaries.View)]
    [EndpointSummary("Dashboard cash flow")]
    [ProducesResponseType<DashboardCashFlowResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DashboardCashFlowResponse>> CashFlow(
        [FromQuery] int endYear,
        [FromQuery] int endMonth,
        [FromQuery] int months = 12,
        CancellationToken cancellationToken = default)
        => Ok((await dispatcher.SendAsync(new GetDashboardCashFlowQuery(endYear, endMonth, months), cancellationToken)).ToResponse());

    [HttpGet("expenses-by-category")]
    [Authorize(Policy = AppPermissions.Expenses.View)]
    [EndpointSummary("Dashboard expenses by category")]
    [ProducesResponseType<DashboardExpensesByCategoryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DashboardExpensesByCategoryResponse>> ExpensesByCategory(
        [FromQuery] int year,
        [FromQuery] int month,
        [FromQuery] int top = 5,
        CancellationToken cancellationToken = default)
        => Ok((await dispatcher.SendAsync(new GetDashboardExpensesByCategoryQuery(year, month, top), cancellationToken)).ToResponse());

    [HttpGet("goals")]
    [Authorize(Policy = AppPermissions.Goals.View)]
    [EndpointSummary("Dashboard goals")]
    [ProducesResponseType<DashboardGoalsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DashboardGoalsResponse>> Goals(
        [FromQuery] int limit = 3,
        CancellationToken cancellationToken = default)
        => Ok((await dispatcher.SendAsync(new GetDashboardGoalsQuery(limit), cancellationToken)).ToResponse());

    [HttpGet("financing")]
    [Authorize(Policy = AppPermissions.Financing.View)]
    [EndpointSummary("Dashboard financing")]
    [ProducesResponseType<DashboardFinancingResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardFinancingResponse>> Financing(CancellationToken cancellationToken = default)
        => Ok((await dispatcher.SendAsync(new GetDashboardFinancingQuery(), cancellationToken)).ToResponse());

    [HttpGet("investments")]
    [Authorize(Policy = AppPermissions.Investments.View)]
    [EndpointSummary("Dashboard investments")]
    [ProducesResponseType<DashboardInvestmentsResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardInvestmentsResponse>> Investments(CancellationToken cancellationToken = default)
        => Ok((await dispatcher.SendAsync(new GetDashboardInvestmentsQuery(), cancellationToken)).ToResponse());

    [HttpGet("upcoming")]
    [Authorize(Policy = AppPermissions.Expenses.View)]
    [EndpointSummary("Dashboard upcoming")]
    [ProducesResponseType<DashboardUpcomingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DashboardUpcomingResponse>> Upcoming(
        [FromQuery] int days = 15,
        CancellationToken cancellationToken = default)
        => Ok((await dispatcher.SendAsync(new GetDashboardUpcomingQuery(days), cancellationToken)).ToResponse());

    [HttpGet("attention")]
    [EndpointSummary("Dashboard attention items")]
    [ProducesResponseType<DashboardAttentionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DashboardAttentionResponse>> Attention(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken cancellationToken = default)
        => Ok((await dispatcher.SendAsync(new GetDashboardAttentionQuery(year, month), cancellationToken)).ToResponse());
}