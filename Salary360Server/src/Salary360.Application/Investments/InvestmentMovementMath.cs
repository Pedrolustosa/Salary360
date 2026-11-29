using Salary360.Application.Common;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Investments;

public static class InvestmentMovementMath
{
    public static bool IsOnOrBefore(int year, int month, int otherYear, int otherMonth)
        => !Competence.IsBefore(otherYear, otherMonth, year, month);

    public static decimal ContributionsInMonth(Investment investment, int year, int month)
        => Money.Round(investment.Movements
            .Where(movement => movement.Year == year
                && movement.Month == month
                && movement.Kind == MovementKind.Contribution)
            .Sum(movement => movement.Amount));

    public static decimal NetFlowsInMonth(Investment investment, int year, int month)
        => Money.Round(investment.Movements
            .Where(movement => movement.Year == year && movement.Month == month)
            .Sum(movement => movement.Kind == MovementKind.Contribution ? movement.Amount : -movement.Amount));

    public static (int Year, int Month)? FirstActivity(IEnumerable<Investment> investments)
    {
        (int Year, int Month)? first = null;
        foreach (var investment in investments)
        {
            foreach (var movement in investment.Movements)
                first = Earliest(first, movement.Year, movement.Month);

            foreach (var valuation in investment.Valuations)
                first = Earliest(first, valuation.Year, valuation.Month);
        }

        return first;
    }

    private static (int Year, int Month)? Earliest((int Year, int Month)? current, int year, int month)
        => current is null || Competence.IsBefore(year, month, current.Value.Year, current.Value.Month)
            ? (year, month)
            : current;
}
