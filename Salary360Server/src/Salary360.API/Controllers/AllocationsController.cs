using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Salary360.API.Contracts.Requests.Allocations;
using Salary360.API.Contracts.Responses.Allocations;
using Salary360.Application.Allocations.Commands;
using Salary360.Application.Allocations.Dtos;
using Salary360.Application.Allocations.Queries;
using Salary360.Application.Common;
using Salary360.Application.Interfaces.Messaging;

namespace Salary360.API.Controllers;

[ApiController]
[Route("api/allocations")]
[Tags("Allocations")]
[Authorize]
public sealed class AllocationsController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = AppPermissions.Allocations.View)]
    [EndpointSummary("Get salary allocation for competence")]
    [ProducesResponseType<SalaryAllocationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SalaryAllocationResponse>> Get(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken cancellationToken)
    {
        var allocation = await dispatcher.SendAsync(new GetAllocationQuery(year, month), cancellationToken);
        return allocation is null ? NoContent() : Ok(allocation.ToResponse());
    }

    [HttpPut]
    [Authorize(Policy = AppPermissions.Allocations.Update)]
    [EndpointSummary("Save salary allocation for competence")]
    [ProducesResponseType<SalaryAllocationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<SalaryAllocationResponse>> Save(
        [FromBody] SaveAllocationRequest request, CancellationToken cancellationToken)
    {
        var saved = await dispatcher.SendAsync(
            new SaveAllocationCommand(
                request.Year,
                request.Month,
                request.Lines
                    .Select(line => new AllocationLineInputDto(line.Name, line.Type, line.Amount, line.GoalId, line.InvestmentId))
                    .ToList()),
            cancellationToken);
        return Ok(saved.ToResponse());
    }

    [HttpPost("copy")]
    [Authorize(Policy = AppPermissions.Allocations.Create)]
    [EndpointSummary("Copy salary allocation between competences")]
    [ProducesResponseType<CopyAllocationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CopyAllocationResponse>> Copy(
        [FromBody] CopyAllocationRequest request, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(
            new CopyAllocationCommand(
                request.FromYear,
                request.FromMonth,
                request.ToYear,
                request.ToMonth),
            cancellationToken);
        return Ok(result.ToResponse());
    }
}
