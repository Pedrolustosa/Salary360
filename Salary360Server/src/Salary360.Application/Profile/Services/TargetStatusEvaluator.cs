using Salary360.Application.Profile.Interfaces;
using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Services;

public sealed class TargetStatusEvaluator : ITargetStatusEvaluator
{
    public const decimal TolerancePoints = 2m;

    public TargetStatus CompareLevel(decimal actual, decimal target)
    {
        if (actual == target)
            return TargetStatus.OnTarget;
        return actual < target ? TargetStatus.Below : TargetStatus.Above;
    }

    public TargetStatus ComparePoints(decimal differencePoints)
    {
        if (Math.Abs(differencePoints) <= TolerancePoints)
            return TargetStatus.WithinTarget;
        return differencePoints > 0 ? TargetStatus.Over : TargetStatus.Under;
    }

    public decimal RoundMonths(decimal value)
        => Math.Round(value, 1, MidpointRounding.ToEven);

    public decimal RoundPercent(decimal value)
        => Math.Round(value, 2, MidpointRounding.ToEven);
}
