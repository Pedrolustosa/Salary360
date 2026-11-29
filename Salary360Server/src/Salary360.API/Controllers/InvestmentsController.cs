using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Salary360.API.Contracts.Requests.Investments;
using Salary360.API.Contracts.Responses.Investments;
using Salary360.Application.Common;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Investments.Commands;
using Salary360.Application.Investments.Enums;
using Salary360.Application.Investments.Queries;
using Salary360.Domain.Enums;

namespace Salary360.API.Controllers;

[ApiController]
[Route("api/investments")]
[Tags("Investments")]
[Authorize]
public sealed class InvestmentsController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = AppPermissions.Investments.View)]
    [EndpointSummary("List investments")]
    [ProducesResponseType<PagedInvestmentsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedInvestmentsResponse>> List(
        [FromQuery] InvestmentListStatus status = InvestmentListStatus.Active,
        [FromQuery] InvestmentType? type = null,
        [FromQuery(Name = "class")] InvestmentClass? investmentClass = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await dispatcher.SendAsync(
            new ListInvestmentsQuery(status, type, investmentClass, page, pageSize), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpGet("overview")]
    [Authorize(Policy = AppPermissions.Investments.View)]
    [EndpointSummary("Portfolio overview")]
    [ProducesResponseType<PortfolioOverviewResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PortfolioOverviewResponse>> Overview(CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new GetPortfolioOverviewQuery(), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpGet("series")]
    [Authorize(Policy = AppPermissions.Investments.View)]
    [EndpointSummary("Portfolio value series")]
    [ProducesResponseType<IReadOnlyList<PortfolioSeriesPointResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<PortfolioSeriesPointResponse>>> Series(
        [FromQuery] int fromYear,
        [FromQuery] int fromMonth,
        [FromQuery] int toYear,
        [FromQuery] int toMonth,
        CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(
            new GetPortfolioSeriesQuery(fromYear, fromMonth, toYear, toMonth), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpGet("projection")]
    [Authorize(Policy = AppPermissions.Investments.View)]
    [EndpointSummary("Investment projection")]
    [ProducesResponseType<InvestmentProjectionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvestmentProjectionResponse>> Projection(
        [FromQuery] Guid? investmentId = null,
        [FromQuery] decimal? monthlyContribution = null,
        [FromQuery] decimal annualRatePercent = 8m,
        [FromQuery] int horizonMonths = 120,
        CancellationToken cancellationToken = default)
    {
        var result = await dispatcher.SendAsync(
            new GetInvestmentProjectionQuery(investmentId, monthlyContribution, annualRatePercent, horizonMonths),
            cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = AppPermissions.Investments.View)]
    [EndpointSummary("Get investment detail")]
    [ProducesResponseType<InvestmentDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvestmentDetailResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new GetInvestmentQuery(id), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPost]
    [Authorize(Policy = AppPermissions.Investments.Create)]
    [EndpointSummary("Create investment")]
    [ProducesResponseType<InvestmentListItemResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<InvestmentListItemResponse>> Create(
        [FromBody] CreateInvestmentRequest request, CancellationToken cancellationToken)
    {
        var created = await dispatcher.SendAsync(
            new CreateInvestmentCommand(
                request.Name,
                request.Type,
                request.Institution,
                request.ColorKey,
                request.IconKey,
                request.Notes),
            cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created.ToResponse());
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AppPermissions.Investments.Update)]
    [EndpointSummary("Update investment")]
    [ProducesResponseType<InvestmentListItemResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<InvestmentListItemResponse>> Update(
        Guid id, [FromBody] UpdateInvestmentRequest request, CancellationToken cancellationToken)
    {
        var updated = await dispatcher.SendAsync(
            new UpdateInvestmentCommand(
                id,
                request.Name,
                request.Type,
                request.Institution,
                request.ColorKey,
                request.IconKey,
                request.Notes),
            cancellationToken);
        return Ok(updated.ToResponse());
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AppPermissions.Investments.Delete)]
    [EndpointSummary("Delete investment")]
    [ProducesResponseType<DeleteInvestmentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DeleteInvestmentResponse>> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new DeleteInvestmentCommand(id), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPatch("{id:guid}/archived")]
    [Authorize(Policy = AppPermissions.Investments.Update)]
    [EndpointSummary("Archive or unarchive investment")]
    [ProducesResponseType<InvestmentListItemResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvestmentListItemResponse>> SetArchived(
        Guid id, [FromBody] SetInvestmentArchivedRequest request, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(
            new SetInvestmentArchivedCommand(id, request.IsArchived), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpGet("{id:guid}/movements")]
    [Authorize(Policy = AppPermissions.Investments.View)]
    [EndpointSummary("List investment movements")]
    [ProducesResponseType<PagedInvestmentMovementsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedInvestmentMovementsResponse>> ListMovements(
        Guid id,
        [FromQuery] MovementKind? kind = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await dispatcher.SendAsync(
            new ListInvestmentMovementsQuery(id, kind, page, pageSize), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPost("{id:guid}/movements")]
    [Authorize(Policy = AppPermissions.Investments.Update)]
    [EndpointSummary("Add investment movement")]
    [ProducesResponseType<InvestmentMovementResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<InvestmentMovementResponse>> AddMovement(
        Guid id, [FromBody] AddInvestmentMovementRequest request, CancellationToken cancellationToken)
    {
        var created = await dispatcher.SendAsync(
            new AddInvestmentMovementCommand(id, request.Kind, request.Amount, request.Year, request.Month, request.Note),
            cancellationToken);
        return CreatedAtAction(nameof(ListMovements), new { id }, created.ToResponse());
    }

    [HttpPut("{id:guid}/movements/{movementId:guid}")]
    [Authorize(Policy = AppPermissions.Investments.Update)]
    [EndpointSummary("Update investment movement")]
    [ProducesResponseType<InvestmentMovementResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<InvestmentMovementResponse>> UpdateMovement(
        Guid id,
        Guid movementId,
        [FromBody] UpdateInvestmentMovementRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await dispatcher.SendAsync(
            new UpdateInvestmentMovementCommand(
                id, movementId, request.Kind, request.Amount, request.Year, request.Month, request.Note),
            cancellationToken);
        return Ok(updated.ToResponse());
    }

    [HttpDelete("{id:guid}/movements/{movementId:guid}")]
    [Authorize(Policy = AppPermissions.Investments.Update)]
    [EndpointSummary("Delete investment movement")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DeleteMovement(
        Guid id, Guid movementId, CancellationToken cancellationToken)
    {
        await dispatcher.SendAsync(new DeleteInvestmentMovementCommand(id, movementId), cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:guid}/valuations")]
    [Authorize(Policy = AppPermissions.Investments.View)]
    [EndpointSummary("List investment valuations")]
    [ProducesResponseType<PagedInvestmentValuationsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedInvestmentValuationsResponse>> ListValuations(
        Guid id,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await dispatcher.SendAsync(
            new ListInvestmentValuationsQuery(id, page, pageSize), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPut("{id:guid}/valuations")]
    [Authorize(Policy = AppPermissions.Investments.Update)]
    [EndpointSummary("Set investment valuation")]
    [ProducesResponseType<InvestmentValuationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<InvestmentValuationResponse>> SetValuation(
        Guid id, [FromBody] SetInvestmentValuationRequest request, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(
            new SetInvestmentValuationCommand(id, request.Year, request.Month, request.MarketValue),
            cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpDelete("{id:guid}/valuations/{valuationId:guid}")]
    [Authorize(Policy = AppPermissions.Investments.Update)]
    [EndpointSummary("Delete investment valuation")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteValuation(
        Guid id, Guid valuationId, CancellationToken cancellationToken)
    {
        await dispatcher.SendAsync(new DeleteInvestmentValuationCommand(id, valuationId), cancellationToken);
        return NoContent();
    }
}
