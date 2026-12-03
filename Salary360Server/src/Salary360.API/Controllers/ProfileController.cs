using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Salary360.API.Contracts.Requests.Profile;
using Salary360.API.Contracts.Responses.Profile;
using Salary360.Application.Common;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Profile.Commands;
using Salary360.Application.Profile.Queries;

namespace Salary360.API.Controllers;

[ApiController]
[Route("api/profile")]
[Tags("Profile")]
[Authorize]
public sealed class ProfileController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = AppPermissions.FinancialProfile.View)]
    [EndpointSummary("Get the financial profile or its defaults")]
    [ProducesResponseType<FinancialProfileResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<FinancialProfileResponse>> Get(CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new GetFinancialProfileQuery(), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpPut]
    [Authorize(Policy = AppPermissions.FinancialProfile.Update)]
    [EndpointSummary("Create or update the financial profile")]
    [ProducesResponseType<FinancialProfileResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<FinancialProfileResponse>> Upsert(
        [FromBody] UpsertFinancialProfileRequest request,
        CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(
            new UpsertFinancialProfileCommand(
                request.EmergencyReserveMonths,
                request.TargetSavingsRatePercent,
                request.AllocationModel,
                request.NeedsPercent,
                request.WantsPercent,
                request.FuturePercent,
                request.SalaryPayday,
                request.DefaultSimulatorHorizonMonths,
                request.DefaultInvestmentAnnualRatePercent,
                request.PrivacyMode,
                request.DefaultDashboardMonths,
                request.Notes,
                request.EmergencyGoalId,
                (request.CategoryGroups ?? [])
                    .Select(group => new CategoryBudgetGroupInput(group.CategoryId, group.Group))
                    .ToList()),
            cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpDelete]
    [Authorize(Policy = AppPermissions.FinancialProfile.Update)]
    [EndpointSummary("Reset the financial profile to defaults")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Reset(CancellationToken cancellationToken)
    {
        await dispatcher.SendAsync(new ResetFinancialProfileCommand(), cancellationToken);
        return NoContent();
    }

    [HttpGet("indicators")]
    [Authorize(Policy = AppPermissions.FinancialProfile.View)]
    [EndpointSummary("Get derived profile indicators for a month")]
    [ProducesResponseType<ProfileIndicatorsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ProfileIndicatorsResponse>> Indicators(
        [FromQuery] int? year,
        [FromQuery] int? month,
        CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(new GetProfileIndicatorsQuery(year, month), cancellationToken);
        return Ok(result.ToResponse());
    }
}
