using Salary360.Application.Common.Exceptions;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Goals;
using Salary360.Application.Goals.Enums;
using Salary360.Application.Goals.Interfaces;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Common;

namespace Salary360.Application.Financing.Queries;

public sealed class GetDownPaymentFundingQueryHandler(
    IFinancingPlanRepository planRepository,
    IGoalRepository goalRepository,
    IGoalPaceEvaluator paceEvaluator,
    ICurrentUser currentUser,
    TimeProvider time) : IQueryHandler<GetDownPaymentFundingQuery, DownPaymentFundingDto>
{
    public async Task<DownPaymentFundingDto> HandleAsync(
        GetDownPaymentFundingQuery request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        var plan = await planRepository.GetByIdForUserAsync(request.PlanId, userId, cancellationToken)
            ?? throw new NotFoundException("FinancingPlan", request.PlanId, "plan_not_found");

        var downPayment = plan.DownPayment;
        if (plan.DownPaymentGoalId is null)
        {
            return new DownPaymentFundingDto(
                null,
                null,
                downPayment,
                0m,
                downPayment,
                false,
                null,
                false);
        }

        var goal = await goalRepository.GetByIdForUserAsync(plan.DownPaymentGoalId.Value, userId, cancellationToken);
        if (goal is null)
        {
            return new DownPaymentFundingDto(
                plan.DownPaymentGoalId,
                null,
                downPayment,
                0m,
                downPayment,
                false,
                null,
                false);
        }

        var saved = goal.SavedAmount;
        var gap = Money.Round(Math.Max(0m, downPayment - saved));
        var (year, month) = GoalCompetence.Current(time);
        var expected = paceEvaluator.CalculateExpectedSaved(
            goal.InitialAmount,
            downPayment,
            goal.StartYear,
            goal.StartMonth,
            goal.DeadlineYear,
            goal.DeadlineMonth,
            year,
            month);
        var pace = paceEvaluator.Evaluate(
            saved,
            downPayment,
            expected,
            year,
            month,
            goal.DeadlineYear,
            goal.DeadlineMonth);

        var covers = saved >= downPayment
            || pace is GoalPace.Ahead or GoalPace.OnTrack or GoalPace.Completed;

        return new DownPaymentFundingDto(
            goal.Id,
            goal.Name,
            downPayment,
            saved,
            gap,
            true,
            pace,
            covers);
    }
}
