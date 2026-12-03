using Salary360.Domain.Enums;

namespace Salary360.Application.Profile.Interfaces;

public interface ITargetStatusEvaluator
{
    TargetStatus CompareLevel(decimal actual, decimal target);

    TargetStatus ComparePoints(decimal differencePoints);

    decimal RoundMonths(decimal value);

    decimal RoundPercent(decimal value);
}
