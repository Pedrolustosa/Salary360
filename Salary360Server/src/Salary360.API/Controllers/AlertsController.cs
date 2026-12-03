using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Salary360.API.Contracts.Requests.Alerts;
using Salary360.API.Contracts.Responses.Alerts;
using Salary360.API.Extensions;
using Salary360.Application.Alerts.Commands;
using Salary360.Application.Alerts.Queries;
using Salary360.Application.Common;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Domain.Enums;

namespace Salary360.API.Controllers;

[ApiController]
[Route("api/alerts")]
[Tags("Alerts")]
[Authorize]
public sealed class AlertsController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = AppPermissions.Alerts.View)]
    [EndpointSummary("List alerts")]
    [ProducesResponseType<PagedAlertsResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedAlertsResponse>> List(
        [FromQuery] AlertStatus? status = null,
        [FromQuery] AlertCategory? category = null,
        [FromQuery] AlertSeverity? severity = null,
        [FromQuery] bool unreadOnly = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await dispatcher.SendAsync(
            new ListAlertsQuery(status, category, severity, unreadOnly, page, pageSize),
            cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpGet("summary")]
    [Authorize(Policy = AppPermissions.Alerts.View)]
    [EndpointSummary("Alerts summary")]
    [ProducesResponseType<AlertsSummaryResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AlertsSummaryResponse>> Summary(CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new GetAlertsSummaryQuery(), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpGet("preferences")]
    [Authorize(Policy = AppPermissions.Alerts.View)]
    [EndpointSummary("Get alert preferences")]
    [ProducesResponseType<AlertPreferencesResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AlertPreferencesResponse>> GetPreferences(CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new GetAlertPreferencesQuery(), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPut("preferences")]
    [Authorize(Policy = AppPermissions.Alerts.Update)]
    [EndpointSummary("Save alert preferences")]
    [ProducesResponseType<AlertPreferencesResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AlertPreferencesResponse>> SavePreferences(
        [FromBody] SaveAlertPreferencesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(
            new SaveAlertPreferencesCommand(
                request.InAppEnabled,
                request.EmailEnabled,
                request.MinimumEmailSeverity,
                request.EnabledCategories,
                request.DueReminderLeadDays,
                request.Language),
            cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPost("{id:guid}/read")]
    [Authorize(Policy = AppPermissions.Alerts.Update)]
    [ProducesResponseType<AlertResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlertResponse>> MarkRead(Guid id, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new MarkAlertReadCommand(id), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPost("read-all")]
    [Authorize(Policy = AppPermissions.Alerts.Update)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkAllRead(CancellationToken cancellationToken)
    {
        await dispatcher.SendAsync(new MarkAllAlertsReadCommand(), cancellationToken);
        return Ok();
    }

    [HttpPost("{id:guid}/dismiss")]
    [Authorize(Policy = AppPermissions.Alerts.Update)]
    [ProducesResponseType<AlertResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlertResponse>> Dismiss(Guid id, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new DismissAlertCommand(id), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPost("{id:guid}/restore")]
    [Authorize(Policy = AppPermissions.Alerts.Update)]
    [ProducesResponseType<AlertResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlertResponse>> Restore(Guid id, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new RestoreAlertCommand(id), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPost("{id:guid}/snooze")]
    [Authorize(Policy = AppPermissions.Alerts.Update)]
    [ProducesResponseType<AlertResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlertResponse>> Snooze(
        Guid id, [FromBody] SnoozeAlertRequest request, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new SnoozeAlertCommand(id, request.Days), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPost("evaluate")]
    [Authorize(Policy = AppPermissions.Alerts.Update)]
    [EnableRateLimiting(ApiServiceCollectionExtensions.AlertsEvaluateRateLimitPolicy)]
    [ProducesResponseType<EvaluateAlertsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<EvaluateAlertsResponse>> Evaluate(CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new EvaluateMyAlertsCommand(), cancellationToken);
        return Ok(result.ToResponse());
    }
}