using Salary360.Application.Allocations.Interfaces;
using Salary360.Application.Common;
using Salary360.Application.Expenses.Interfaces;
using Salary360.Application.Profile.Dtos;
using Salary360.Application.Profile.Interfaces;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Services;

public sealed class ProfileIndicatorCalculator(
    IFinancialProfileRepository repository,
    IFinancialProfileDefaults defaults,
    IExpenseMonthTotalsReader expenseReader,
    IAllocationCompetenceReader allocationReader,
    ISalaryRecordRepository salaryRepository,
    IGoalRepository goalRepository,
    IBudgetGroupResolver groupResolver,
    IEnumerable<IProfileIndicator> indicators) : IProfileIndicatorCalculator
{
    public async Task<ProfileIndicatorsDto> CalculateAsync(
        Guid userId,
        int year,
        int month,
        IReadOnlySet<string> grantedPermissions,
        CancellationToken cancellationToken = default)
    {
        var profile = await repository.GetByUserIdAsync(userId, cancellationToken);
        var baseline = defaults.Create();
        var groups = profile is null
            ? new Dictionary<Guid, BudgetGroup>()
            : (await repository.ListGroupsAsync(userId, cancellationToken))
                .ToDictionary(group => group.CategoryId, group => group.Group);

        var canExpenses = grantedPermissions.Contains(AppPermissions.Expenses.View);
        var canGoals = grantedPermissions.Contains(AppPermissions.Goals.View);
        var canSalaries = grantedPermissions.Contains(AppPermissions.Salaries.View);
        var canAllocations = grantedPermissions.Contains(AppPermissions.Allocations.View);

        decimal? net = null;
        if (canSalaries)
        {
            var salary = await salaryRepository.GetByCompetenceAsync(userId, year, month, cancellationToken);
            net = salary?.NetAmount;
        }

        var hasAllocation = false;
        decimal plannedReserve = 0m;
        decimal plannedInvestment = 0m;
        if (canAllocations)
        {
            var allocation = await allocationReader.GetByCompetenceAsync(userId, year, month, cancellationToken);
            if (allocation is not null)
            {
                hasAllocation = true;
                plannedReserve = allocation.TotalReserve;
                plannedInvestment = allocation.TotalInvestment;
            }
        }

        var hasExpenses = false;
        decimal needsSpent = 0m;
        decimal wantsSpent = 0m;
        IReadOnlyList<Guid> unclassified = [];
        decimal? average = null;
        if (canExpenses)
        {
            var summary = await expenseReader.GetMonthSummaryAsync(userId, year, month, cancellationToken);
            hasExpenses = summary.Total > 0m;
            var split = groupResolver.Split(summary.ByCategory, groups);
            needsSpent = split.Needs;
            wantsSpent = split.Wants;
            unclassified = split.UnclassifiedCategoryIds;

            var start = new DateOnly(year, month, 1).AddMonths(-2);
            var series = await expenseReader.GetSeriesAsync(
                userId, start.Year, start.Month, year, month, cancellationToken);
            var sum = series.Sum(point => point.TotalFixed + point.TotalVariable);
            average = sum == 0m ? null : Money.Round(sum / 3m);
        }

        var hasEmergencyGoal = false;
        decimal saved = 0m;
        if (canGoals)
        {
            var active = await goalRepository.ListActiveForOverviewAsync(userId, cancellationToken);
            var funds = active.Where(goal => goal.Type == GoalType.EmergencyFund).ToList();
            if (funds.Count > 0)
            {
                hasEmergencyGoal = true;
                saved = funds.Sum(goal => goal.SavedAmount);
            }
            else if (profile?.EmergencyGoalId is Guid goalId)
            {
                var chosen = await goalRepository.GetByIdForUserAsync(goalId, userId, cancellationToken);
                if (chosen is not null)
                {
                    hasEmergencyGoal = true;
                    saved = chosen.SavedAmount;
                }
            }
        }

        var context = new ProfileIndicatorContext
        {
            EmergencyReserveMonths = profile?.EmergencyReserveMonths ?? baseline.EmergencyReserveMonths,
            TargetSavingsRatePercent = profile?.TargetSavingsRatePercent ?? baseline.TargetSavingsRatePercent,
            NeedsPercent = profile?.NeedsPercent ?? baseline.NeedsPercent,
            WantsPercent = profile?.WantsPercent ?? baseline.WantsPercent,
            FuturePercent = profile?.FuturePercent ?? baseline.FuturePercent,
            HasEmergencyGoal = hasEmergencyGoal,
            SavedEmergency = saved,
            AverageMonthlyExpenses = average,
            NetAmount = net,
            HasAllocation = hasAllocation,
            PlannedReserve = plannedReserve,
            PlannedInvestment = plannedInvestment,
            HasExpenses = hasExpenses,
            NeedsSpent = needsSpent,
            WantsSpent = wantsSpent,
            UnclassifiedCategoryIds = unclassified
        };

        LevelIndicatorDto? emergency = null;
        LevelIndicatorDto? savings = null;
        AdherenceDto? adherence = null;
        var omitted = new List<string>();

        foreach (var indicator in indicators)
        {
            var key = indicator.GetKey();
            if (IsOmitted(key, canExpenses, canGoals, canSalaries, canAllocations))
            {
                omitted.Add(key);
                continue;
            }

            switch (indicator.Evaluate(context))
            {
                case LevelIndicatorPiece level when key == ProfileIndicatorKeys.EmergencyReserve:
                    emergency = level.Value;
                    break;
                case LevelIndicatorPiece level when key == ProfileIndicatorKeys.SavingsRate:
                    savings = level.Value;
                    break;
                case AdherenceIndicatorPiece piece:
                    adherence = piece.Value;
                    break;
            }
        }

        return new ProfileIndicatorsDto(
            year,
            month,
            profile is null,
            emergency,
            savings,
            adherence,
            omitted);
    }

    private static bool IsOmitted(
        string key,
        bool canExpenses,
        bool canGoals,
        bool canSalaries,
        bool canAllocations)
        => key switch
        {
            ProfileIndicatorKeys.EmergencyReserve => !canGoals || !canExpenses,
            ProfileIndicatorKeys.SavingsRate => !canAllocations || !canSalaries,
            ProfileIndicatorKeys.BudgetAdherence => !canExpenses || !canAllocations || !canSalaries,
            _ => false
        };
}
