using Salary360.Application.Profile.Dtos;
using Salary360.Application.Profile.Interfaces;
using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Services;

public sealed class EmergencyReserveIndicator(ITargetStatusEvaluator evaluator) : IProfileIndicator
{
    public string GetKey() => ProfileIndicatorKeys.EmergencyReserve;

    public ProfileIndicatorPiece Evaluate(ProfileIndicatorContext context)
    {
        if (!context.HasEmergencyGoal || context.AverageMonthlyExpenses is not > 0)
        {
            return new LevelIndicatorPiece(
                GetKey(),
                new LevelIndicatorDto(IndicatorState.InsufficientData, null, context.EmergencyReserveMonths, null));
        }

        var months = evaluator.RoundMonths(context.SavedEmergency / context.AverageMonthlyExpenses.Value);
        var status = evaluator.CompareLevel(months, context.EmergencyReserveMonths);
        return new LevelIndicatorPiece(
            GetKey(),
            new LevelIndicatorDto(IndicatorState.Ready, months, context.EmergencyReserveMonths, status));
    }
}
