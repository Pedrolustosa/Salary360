using Salary360.Application.Goals.Dtos;
using Salary360.Domain.Enums;

namespace Salary360.Application.Goals.Interfaces;

public interface IGoalProjectionCalculator
{
    GoalProjectionDto Calculate(
        decimal savedAmount,
        decimal targetAmount,
        int currentYear,
        int currentMonth,
        IReadOnlyList<(int Year, int Month, ContributionKind Kind, decimal Amount)> contributions);
}
