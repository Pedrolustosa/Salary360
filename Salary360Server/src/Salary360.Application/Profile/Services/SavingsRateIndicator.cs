using Salary360.Application.Profile.Dtos;
using Salary360.Application.Profile.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Services;

public sealed class SavingsRateIndicator(ITargetStatusEvaluator evaluator) : IProfileIndicator
{
    public string GetKey() => ProfileIndicatorKeys.SavingsRate;

    public ProfileIndicatorPiece Evaluate(ProfileIndicatorContext context)
    {
        if (!context.HasAllocation || context.NetAmount is not > 0)
        {
            return new LevelIndicatorPiece(
                GetKey(),
                new LevelIndicatorDto(IndicatorState.InsufficientData, null, context.TargetSavingsRatePercent, null));
        }

        var planned = Money.Round(context.PlannedReserve + context.PlannedInvestment);
        var rate = evaluator.RoundPercent(planned / context.NetAmount.Value * 100m);
        var status = evaluator.CompareLevel(rate, context.TargetSavingsRatePercent);
        return new LevelIndicatorPiece(
            GetKey(),
            new LevelIndicatorDto(IndicatorState.Ready, rate, context.TargetSavingsRatePercent, status));
    }
}
