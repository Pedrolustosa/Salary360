using Salary360.Application.Profile.Dtos;
using Salary360.Application.Profile.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Services;

public sealed class BudgetModelAdherenceIndicator(ITargetStatusEvaluator evaluator) : IProfileIndicator
{
    public string GetKey() => ProfileIndicatorKeys.BudgetAdherence;

    public ProfileIndicatorPiece Evaluate(ProfileIndicatorContext context)
    {
        var targets = new (BudgetGroup Group, decimal Target, decimal Spent)[]
        {
            (BudgetGroup.Needs, context.NeedsPercent, context.NeedsSpent),
            (BudgetGroup.Wants, context.WantsPercent, context.WantsSpent),
            (BudgetGroup.Future, context.FuturePercent, Money.Round(context.PlannedReserve + context.PlannedInvestment))
        };

        if (!context.HasExpenses || !context.HasAllocation || context.NetAmount is not > 0)
        {
            var empty = targets.Select(item => new GroupAdherenceDto(item.Group, item.Target, null, null, null)).ToList();
            return new AdherenceIndicatorPiece(
                GetKey(),
                new AdherenceDto(IndicatorState.InsufficientData, empty, context.UnclassifiedCategoryIds));
        }

        var groups = targets.Select(item =>
        {
            var actual = evaluator.RoundPercent(item.Spent / context.NetAmount!.Value * 100m);
            var target = evaluator.RoundPercent(item.Target);
            var difference = evaluator.RoundPercent(actual - target);
            return new GroupAdherenceDto(
                item.Group,
                target,
                actual,
                difference,
                evaluator.ComparePoints(difference));
        }).ToList();

        return new AdherenceIndicatorPiece(
            GetKey(),
            new AdherenceDto(IndicatorState.Ready, groups, context.UnclassifiedCategoryIds));
    }
}
