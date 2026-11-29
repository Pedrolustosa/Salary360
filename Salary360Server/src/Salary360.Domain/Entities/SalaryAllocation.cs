using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Domain.Entities;

public sealed class SalaryAllocation : AggregateRoot
{
    public const int MaxLines = 50;
    public const int MaxLineNameLength = AllocationLine.MaxNameLength;

    private readonly List<AllocationLine> _lines = [];

    private SalaryAllocation()
    {
    }

    public SalaryAllocation(
        Guid userId,
        int year,
        int month,
        IEnumerable<(string Name, AllocationLineType Type, decimal Amount, Guid? GoalId, Guid? InvestmentId)> lines,
        DateTime createdAtUtc)
    {
        UserId = userId;
        CreatedAtUtc = createdAtUtc;
        Apply(year, month, lines, createdAtUtc);
    }

    public Guid UserId { get; private set; }

    public int Year { get; private set; }

    public int Month { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public IReadOnlyCollection<AllocationLine> Lines => _lines.AsReadOnly();

    public decimal TotalReserve
        => Money.Round(_lines.Where(line => line.Type == AllocationLineType.Reserve).Sum(line => line.Amount));

    public decimal TotalInvestment
        => Money.Round(_lines.Where(line => line.Type == AllocationLineType.Investment).Sum(line => line.Amount));

    public decimal TotalAllocated => Money.Round(TotalReserve + TotalInvestment);

    public void Update(
        int year,
        int month,
        IEnumerable<(string Name, AllocationLineType Type, decimal Amount, Guid? GoalId, Guid? InvestmentId)> lines,
        DateTime updatedAtUtc)
        => Apply(year, month, lines, updatedAtUtc);

    public int ClearGoalLinks(Guid goalId, DateTime updatedAtUtc)
    {
        var count = 0;
        foreach (var line in _lines.Where(line => line.GoalId == goalId))
        {
            line.ClearGoalLink();
            count++;
        }

        if (count > 0)
            UpdatedAtUtc = updatedAtUtc;

        return count;
    }

    public int ClearInvestmentLinks(Guid investmentId, DateTime updatedAtUtc)
    {
        var count = 0;
        foreach (var line in _lines.Where(line => line.InvestmentId == investmentId))
        {
            line.ClearInvestmentLink();
            count++;
        }

        if (count > 0)
            UpdatedAtUtc = updatedAtUtc;

        return count;
    }

    private void Apply(
        int year,
        int month,
        IEnumerable<(string Name, AllocationLineType Type, decimal Amount, Guid? GoalId, Guid? InvestmentId)> lines,
        DateTime updatedAtUtc)
    {
        if (year is < 1900 or > 2100)
            throw new DomainException("Year is out of range.", "invalid_year");

        if (month is < 1 or > 12)
            throw new DomainException("Month is out of range.", "invalid_month");

        var lineList = lines.ToList();
        if (lineList.Count > MaxLines)
            throw new DomainException("An allocation cannot have more than 50 lines.", "too_many_lines");

        Year = year;
        Month = month;

        while (_lines.Count > lineList.Count)
            _lines.RemoveAt(_lines.Count - 1);

        for (var index = 0; index < lineList.Count; index++)
        {
            var (name, type, amount, goalId, investmentId) = lineList[index];
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Line name is required.", "required");

            if (name.Trim().Length > MaxLineNameLength)
                throw new DomainException("Line name exceeds the maximum length.", "max_length");

            if (!Enum.IsDefined(type))
                throw new DomainException("Line type is invalid.", "invalid");

            if (amount <= 0 || amount > AllocationLine.MaxAmount)
                throw new DomainException("Line amount must be positive.", "must_be_positive");

            if (type == AllocationLineType.Investment && goalId.HasValue)
                throw new DomainException("Only reserve lines can link to a goal.", "link_requires_reserve");

            if (type == AllocationLineType.Reserve && investmentId.HasValue)
                throw new DomainException("Only investment lines can link to an investment.", "link_requires_investment");

            if (index < _lines.Count)
                _lines[index].Apply(name, type, amount, index, goalId, investmentId);
            else
                _lines.Add(new AllocationLine(Id, name, type, amount, index, goalId, investmentId));
        }

        UpdatedAtUtc = updatedAtUtc;
    }
}
