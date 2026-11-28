using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Salary360.API.Contracts.Requests.Financing;
using Salary360.API.Contracts.Responses.Financing;
using Salary360.Application.Common;
using Salary360.Application.Financing.Commands;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Queries;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Domain.Enums;

namespace Salary360.API.Controllers;

[ApiController]
[Route("api/financing")]
[Tags("Financing")]
[Authorize]
public sealed class FinancingController(IDispatcher dispatcher) : ControllerBase
{
    [HttpPost("simulate")]
    [Authorize(Policy = AppPermissions.Financing.View)]
    [EndpointSummary("Simulate financing")]
    [EndpointDescription("Simulates SAC and/or Price amortization schedules, CET, comparison and insights. Does not persist a plan.")]
    [ProducesResponseType<SimulationResultResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SimulationResultResponse>> Simulate(
        [FromBody] SimulateFinancingRequest request,
        CancellationToken cancellationToken)
    {
        var costs = (request.Costs ?? [])
            .Select(cost => new FinancingCostInputDto(cost.Name, cost.Amount, cost.Financed, cost.CountsTowardCet))
            .ToList();

        var extras = (request.Extras ?? [])
            .Select(extra => new FinancingExtraPaymentInputDto(
                extra.Amount,
                extra.Effect,
                extra.OffsetMonths,
                extra.Year,
                extra.Month))
            .ToList();

        var result = await dispatcher.SendAsync(
            new SimulateFinancingQuery(
                request.AssetType,
                request.AssetValue,
                request.DownPayment,
                request.TermMonths,
                request.Systems,
                request.RateKind,
                request.RatePercent,
                request.InsurancePercentPerMonth,
                request.MonthlyFee,
                costs,
                extras,
                request.FirstInstallmentYear,
                request.FirstInstallmentMonth,
                request.IncludeIncomeCommitment),
            cancellationToken);

        return Ok(result.ToResponse());
    }

    [HttpGet("asset-profiles")]
    [Authorize(Policy = AppPermissions.Financing.View)]
    [EndpointSummary("List financing asset profiles")]
    [ProducesResponseType<IReadOnlyList<FinancingAssetProfileResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FinancingAssetProfileResponse>>> AssetProfiles(
        CancellationToken cancellationToken)
        => Ok((await dispatcher.SendAsync(new ListFinancingAssetProfilesQuery(), cancellationToken)).ToResponse());

    [HttpGet("overview")]
    [Authorize(Policy = AppPermissions.Financing.View)]
    [EndpointSummary("Financing overview")]
    [ProducesResponseType<FinancingOverviewResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<FinancingOverviewResponse>> Overview(CancellationToken cancellationToken)
        => Ok((await dispatcher.SendAsync(new GetFinancingOverviewQuery(), cancellationToken)).ToResponse());

    [HttpGet("plans")]
    [Authorize(Policy = AppPermissions.Financing.View)]
    [EndpointSummary("List financing plans")]
    [ProducesResponseType<IReadOnlyList<FinancingPlanListItemResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FinancingPlanListItemResponse>>> ListPlans(
        [FromQuery] FinancingPlanStatus? status,
        CancellationToken cancellationToken)
        => Ok((await dispatcher.SendAsync(new ListFinancingPlansQuery(status), cancellationToken)).ToResponse());

    [HttpPost("plans")]
    [Authorize(Policy = AppPermissions.Financing.Create)]
    [EndpointSummary("Create financing plan")]
    [ProducesResponseType<FinancingPlanListItemResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<FinancingPlanListItemResponse>> CreatePlan(
        [FromBody] CreateFinancingPlanRequest request,
        CancellationToken cancellationToken)
    {
        var created = await dispatcher.SendAsync(
            new CreateFinancingPlanCommand(
                request.Name,
                request.AssetType,
                request.AssetValue,
                request.DownPayment,
                request.TermMonths,
                request.DownPaymentGoalId,
                request.Notes),
            cancellationToken);
        return CreatedAtAction(nameof(GetPlan), new { id = created.Id }, created.ToResponse());
    }

    [HttpGet("plans/{id:guid}")]
    [Authorize(Policy = AppPermissions.Financing.View)]
    [EndpointSummary("Get financing plan")]
    [ProducesResponseType<FinancingPlanDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FinancingPlanDetailResponse>> GetPlan(
        Guid id, CancellationToken cancellationToken)
        => Ok((await dispatcher.SendAsync(new GetFinancingPlanQuery(id), cancellationToken)).ToResponse());

    [HttpPut("plans/{id:guid}")]
    [Authorize(Policy = AppPermissions.Financing.Update)]
    [EndpointSummary("Update financing plan")]
    [ProducesResponseType<FinancingPlanListItemResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FinancingPlanListItemResponse>> UpdatePlan(
        Guid id,
        [FromBody] UpdateFinancingPlanRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await dispatcher.SendAsync(
            new UpdateFinancingPlanCommand(
                id,
                request.Name,
                request.AssetType,
                request.AssetValue,
                request.DownPayment,
                request.TermMonths,
                request.DownPaymentGoalId,
                request.Notes),
            cancellationToken);
        return Ok(updated.ToResponse());
    }

    [HttpDelete("plans/{id:guid}")]
    [Authorize(Policy = AppPermissions.Financing.Delete)]
    [EndpointSummary("Delete financing plan")]
    [ProducesResponseType<DeleteFinancingPlanResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DeleteFinancingPlanResponse>> DeletePlan(
        Guid id, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new DeleteFinancingPlanCommand(id), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPost("plans/{id:guid}/proposals")]
    [Authorize(Policy = AppPermissions.Financing.Update)]
    [EndpointSummary("Add financing proposal")]
    [ProducesResponseType<FinancingProposalSummaryResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<FinancingProposalSummaryResponse>> AddProposal(
        Guid id,
        [FromBody] UpsertFinancingProposalRequest request,
        CancellationToken cancellationToken)
    {
        var costs = (request.Costs ?? [])
            .Select(cost => new FinancingCostInputDto(cost.Name, cost.Amount, cost.Financed, cost.CountsTowardCet))
            .ToList();

        var created = await dispatcher.SendAsync(
            new AddFinancingProposalCommand(
                id,
                request.Institution,
                request.AmortizationSystem,
                request.RateKind,
                request.RatePercent,
                request.InsurancePercentPerMonth,
                request.MonthlyFee,
                request.Notes,
                costs),
            cancellationToken);

        return CreatedAtAction(nameof(GetPlan), new { id }, created.ToResponse());
    }

    [HttpPut("plans/{id:guid}/proposals/{proposalId:guid}")]
    [Authorize(Policy = AppPermissions.Financing.Update)]
    [EndpointSummary("Update financing proposal")]
    [ProducesResponseType<FinancingProposalSummaryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<FinancingProposalSummaryResponse>> UpdateProposal(
        Guid id,
        Guid proposalId,
        [FromBody] UpsertFinancingProposalRequest request,
        CancellationToken cancellationToken)
    {
        var costs = (request.Costs ?? [])
            .Select(cost => new FinancingCostInputDto(cost.Name, cost.Amount, cost.Financed, cost.CountsTowardCet))
            .ToList();

        var updated = await dispatcher.SendAsync(
            new UpdateFinancingProposalCommand(
                id,
                proposalId,
                request.Institution,
                request.AmortizationSystem,
                request.RateKind,
                request.RatePercent,
                request.InsurancePercentPerMonth,
                request.MonthlyFee,
                request.Notes,
                costs),
            cancellationToken);

        return Ok(updated.ToResponse());
    }

    [HttpDelete("plans/{id:guid}/proposals/{proposalId:guid}")]
    [Authorize(Policy = AppPermissions.Financing.Update)]
    [EndpointSummary("Delete financing proposal")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteProposal(
        Guid id, Guid proposalId, CancellationToken cancellationToken)
    {
        await dispatcher.SendAsync(new DeleteFinancingProposalCommand(id, proposalId), cancellationToken);
        return NoContent();
    }

    [HttpGet("plans/{id:guid}/comparison")]
    [Authorize(Policy = AppPermissions.Financing.View)]
    [EndpointSummary("Compare financing proposals")]
    [ProducesResponseType<FinancingPlanComparisonResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FinancingPlanComparisonResponse>> Comparison(
        Guid id,
        [FromQuery] decimal minPercent = 0m,
        [FromQuery] decimal maxPercent = 40m,
        [FromQuery] decimal stepPercent = 5m,
        CancellationToken cancellationToken = default)
        => Ok((await dispatcher.SendAsync(
            new GetFinancingComparisonQuery(id, minPercent, maxPercent, stepPercent),
            cancellationToken)).ToResponse());

    [HttpGet("plans/{id:guid}/down-payment-funding")]
    [Authorize(Policy = AppPermissions.Financing.View)]
    [EndpointSummary("Down payment funding status")]
    [ProducesResponseType<DownPaymentFundingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DownPaymentFundingResponse>> DownPaymentFunding(
        Guid id, CancellationToken cancellationToken)
        => Ok((await dispatcher.SendAsync(new GetDownPaymentFundingQuery(id), cancellationToken)).ToResponse());

    [HttpPost("plans/{id:guid}/contract")]
    [Authorize(Policy = AppPermissions.Financing.Update)]
    [EndpointSummary("Contract financing plan")]
    [ProducesResponseType<FinancingPlanDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<FinancingPlanDetailResponse>> Contract(
        Guid id,
        [FromBody] ContractFinancingPlanRequest request,
        CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(
            new ContractFinancingPlanCommand(
                id,
                request.ProposalId,
                request.FirstInstallmentYear,
                request.FirstInstallmentMonth),
            cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpDelete("plans/{id:guid}/contract")]
    [Authorize(Policy = AppPermissions.Financing.Update)]
    [EndpointSummary("Cancel financing contract")]
    [ProducesResponseType<FinancingPlanDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<FinancingPlanDetailResponse>> CancelContract(
        Guid id, CancellationToken cancellationToken)
        => Ok((await dispatcher.SendAsync(new CancelFinancingContractCommand(id), cancellationToken)).ToResponse());

    [HttpGet("plans/{id:guid}/schedule")]
    [Authorize(Policy = AppPermissions.Financing.View)]
    [EndpointSummary("Get financing schedule")]
    [ProducesResponseType<PagedFinancingScheduleResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedFinancingScheduleResponse>> Schedule(
        Guid id,
        [FromQuery] Guid? proposalId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 120,
        CancellationToken cancellationToken = default)
        => Ok((await dispatcher.SendAsync(
            new GetFinancingScheduleQuery(id, proposalId, page, pageSize),
            cancellationToken)).ToResponse());

    [HttpGet("plans/{id:guid}/status")]
    [Authorize(Policy = AppPermissions.Financing.View)]
    [EndpointSummary("Get contracted financing status")]
    [ProducesResponseType<FinancingStatusResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<FinancingStatusResponse>> Status(
        Guid id, CancellationToken cancellationToken)
        => Ok((await dispatcher.SendAsync(new GetFinancingStatusQuery(id), cancellationToken)).ToResponse());

    [HttpPost("plans/{id:guid}/extra-payments")]
    [Authorize(Policy = AppPermissions.Financing.Update)]
    [EndpointSummary("Add financing extra payment")]
    [ProducesResponseType<FinancingExtraPaymentResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<FinancingExtraPaymentResponse>> AddExtraPayment(
        Guid id,
        [FromBody] AddFinancingExtraPaymentRequest request,
        CancellationToken cancellationToken)
    {
        var created = await dispatcher.SendAsync(
            new AddFinancingExtraPaymentCommand(
                id,
                request.Year,
                request.Month,
                request.Amount,
                request.Effect),
            cancellationToken);
        return CreatedAtAction(nameof(GetPlan), new { id }, created.ToResponse());
    }

    [HttpDelete("plans/{id:guid}/extra-payments/{extraPaymentId:guid}")]
    [Authorize(Policy = AppPermissions.Financing.Update)]
    [EndpointSummary("Delete financing extra payment")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteExtraPayment(
        Guid id, Guid extraPaymentId, CancellationToken cancellationToken)
    {
        await dispatcher.SendAsync(new DeleteFinancingExtraPaymentCommand(id, extraPaymentId), cancellationToken);
        return NoContent();
    }

    [HttpPost("plans/{id:guid}/sync-expenses")]
    [Authorize(Policy = AppPermissions.Financing.Update)]
    [EndpointSummary("Sync financing expenses")]
    [ProducesResponseType<SyncFinancingExpensesResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SyncFinancingExpensesResponse>> SyncExpenses(
        Guid id, CancellationToken cancellationToken)
        => Ok((await dispatcher.SendAsync(new SyncFinancingExpensesCommand(id), cancellationToken)).ToResponse());
}
