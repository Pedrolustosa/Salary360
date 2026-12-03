using Salary360.Application.Common.Exceptions;
using Salary360.Application.Interfaces.Identity;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Profile.Dtos;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
using Salary360.Domain.Interfaces;

namespace Salary360.Application.Profile.Commands;

public sealed class UpsertFinancialProfileCommandHandler(
    IFinancialProfileRepository repository,
    IExpenseCategoryRepository categories,
    IGoalRepository goals,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider time) : ICommandHandler<UpsertFinancialProfileCommand, FinancialProfileDto>
{
    public async Task<FinancialProfileDto> HandleAsync(
        UpsertFinancialProfileCommand request, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.GetUserId();
        foreach (var group in request.CategoryGroups)
        {
            var category = await categories.GetByIdAsync(group.CategoryId, cancellationToken);
            if (category is null || category.UserId != userId)
                throw new NotFoundException("ExpenseCategory", group.CategoryId, "category_not_found");
        }

        if (request.EmergencyGoalId is Guid goalId)
        {
            var goal = await goals.GetByIdForUserAsync(goalId, userId, cancellationToken);
            if (goal is null)
                throw new NotFoundException("Goal", goalId, "goal_not_found");
        }

        var now = time.GetUtcNow().UtcDateTime;
        var (needs, wants, future) = ResolvePercents(request);
        var profile = await repository.GetByUserIdAsync(userId, cancellationToken);
        if (profile is null)
        {
            profile = FinancialProfile.Create(
                userId,
                request.EmergencyReserveMonths,
                request.TargetSavingsRatePercent,
                request.AllocationModel,
                needs,
                wants,
                future,
                request.SalaryPayday,
                request.DefaultSimulatorHorizonMonths,
                request.DefaultInvestmentAnnualRatePercent,
                request.PrivacyMode,
                request.DefaultDashboardMonths,
                request.Notes,
                request.EmergencyGoalId,
                now);
            repository.Add(profile);
        }
        else
        {
            profile.Update(
                request.EmergencyReserveMonths,
                request.TargetSavingsRatePercent,
                request.AllocationModel,
                needs,
                wants,
                future,
                request.SalaryPayday,
                request.DefaultSimulatorHorizonMonths,
                request.DefaultInvestmentAnnualRatePercent,
                request.PrivacyMode,
                request.DefaultDashboardMonths,
                request.Notes,
                request.EmergencyGoalId,
                now);
        }

        var groups = request.CategoryGroups
            .Select(group => new CategoryBudgetGroup(userId, group.CategoryId, group.Group))
            .ToList();
        await repository.ReplaceGroupsAsync(userId, groups, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return profile.ToDto(groups);
    }

    private static (decimal Needs, decimal Wants, decimal Future) ResolvePercents(UpsertFinancialProfileCommand request)
    {
        if (request.AllocationModel == AllocationModel.FiftyThirtyTwenty)
        {
            return (
                FinancialProfile.FiftyNeedsPercent,
                FinancialProfile.FiftyWantsPercent,
                FinancialProfile.FiftyFuturePercent);
        }

        return (request.NeedsPercent ?? 0m, request.WantsPercent ?? 0m, request.FuturePercent ?? 0m);
    }
}
