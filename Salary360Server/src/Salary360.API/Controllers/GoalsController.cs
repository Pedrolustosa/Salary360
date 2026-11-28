using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Salary360.API.Contracts.Requests.Goals;
using Salary360.API.Contracts.Responses.Goals;
using Salary360.Application.Common;
using Salary360.Application.Goals.Commands;
using Salary360.Application.Goals.Enums;
using Salary360.Application.Goals.Queries;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Domain.Enums;

namespace Salary360.API.Controllers;

[ApiController]
[Route("api/goals")]
[Tags("Goals")]
[Authorize]
public sealed class GoalsController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = AppPermissions.Goals.View)]
    [EndpointSummary("List goals")]
    [ProducesResponseType<PagedGoalsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedGoalsResponse>> List(
        [FromQuery] GoalListStatus status = GoalListStatus.Active,
        [FromQuery] GoalType? type = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await dispatcher.SendAsync(
            new ListGoalsQuery(status, type, page, pageSize), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpGet("overview")]
    [Authorize(Policy = AppPermissions.Goals.View)]
    [EndpointSummary("Goals overview")]
    [ProducesResponseType<GoalsOverviewResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<GoalsOverviewResponse>> Overview(CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new GetGoalsOverviewQuery(), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = AppPermissions.Goals.View)]
    [EndpointSummary("Get goal detail")]
    [ProducesResponseType<GoalDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GoalDetailResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new GetGoalQuery(id), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPost]
    [Authorize(Policy = AppPermissions.Goals.Create)]
    [EndpointSummary("Create goal")]
    [ProducesResponseType<GoalListItemResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<GoalListItemResponse>> Create(
        [FromBody] CreateGoalRequest request, CancellationToken cancellationToken)
    {
        var created = await dispatcher.SendAsync(
            new CreateGoalCommand(
                request.Name,
                request.Type,
                request.TargetAmount,
                request.InitialAmount,
                request.DeadlineYear,
                request.DeadlineMonth,
                request.ColorKey,
                request.IconKey,
                request.Notes),
            cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created.ToResponse());
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AppPermissions.Goals.Update)]
    [EndpointSummary("Update goal")]
    [ProducesResponseType<GoalListItemResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GoalListItemResponse>> Update(
        Guid id, [FromBody] UpdateGoalRequest request, CancellationToken cancellationToken)
    {
        var updated = await dispatcher.SendAsync(
            new UpdateGoalCommand(
                id,
                request.Name,
                request.Type,
                request.TargetAmount,
                request.InitialAmount,
                request.DeadlineYear,
                request.DeadlineMonth,
                request.ColorKey,
                request.IconKey,
                request.Notes),
            cancellationToken);
        return Ok(updated.ToResponse());
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AppPermissions.Goals.Delete)]
    [EndpointSummary("Delete goal")]
    [ProducesResponseType<DeleteGoalResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DeleteGoalResponse>> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new DeleteGoalCommand(id), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPatch("{id:guid}/archived")]
    [Authorize(Policy = AppPermissions.Goals.Update)]
    [EndpointSummary("Archive or unarchive goal")]
    [ProducesResponseType<GoalListItemResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GoalListItemResponse>> SetArchived(
        Guid id, [FromBody] SetGoalArchivedRequest request, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(
            new SetGoalArchivedCommand(id, request.IsArchived), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpGet("{id:guid}/contributions")]
    [Authorize(Policy = AppPermissions.Goals.View)]
    [EndpointSummary("List goal contributions")]
    [ProducesResponseType<PagedGoalContributionsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedGoalContributionsResponse>> ListContributions(
        Guid id,
        [FromQuery] ContributionKind? kind = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await dispatcher.SendAsync(
            new ListGoalContributionsQuery(id, kind, page, pageSize), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPost("{id:guid}/contributions")]
    [Authorize(Policy = AppPermissions.Goals.Update)]
    [EndpointSummary("Add goal contribution")]
    [ProducesResponseType<GoalContributionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<GoalContributionResponse>> AddContribution(
        Guid id, [FromBody] AddContributionRequest request, CancellationToken cancellationToken)
    {
        var created = await dispatcher.SendAsync(
            new AddContributionCommand(id, request.Kind, request.Amount, request.Year, request.Month, request.Note),
            cancellationToken);
        return CreatedAtAction(nameof(ListContributions), new { id }, created.ToResponse());
    }

    [HttpPut("{id:guid}/contributions/{contributionId:guid}")]
    [Authorize(Policy = AppPermissions.Goals.Update)]
    [EndpointSummary("Update goal contribution")]
    [ProducesResponseType<GoalContributionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<GoalContributionResponse>> UpdateContribution(
        Guid id,
        Guid contributionId,
        [FromBody] UpdateContributionRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await dispatcher.SendAsync(
            new UpdateContributionCommand(
                id, contributionId, request.Kind, request.Amount, request.Year, request.Month, request.Note),
            cancellationToken);
        return Ok(updated.ToResponse());
    }

    [HttpDelete("{id:guid}/contributions/{contributionId:guid}")]
    [Authorize(Policy = AppPermissions.Goals.Update)]
    [EndpointSummary("Delete goal contribution")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DeleteContribution(
        Guid id, Guid contributionId, CancellationToken cancellationToken)
    {
        await dispatcher.SendAsync(new DeleteContributionCommand(id, contributionId), cancellationToken);
        return NoContent();
    }
}
