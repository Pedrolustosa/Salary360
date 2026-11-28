using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Domain.Entities;

public sealed class GoalContribution : Entity
{
    public const int MaxNoteLength = 200;
    public const decimal MaxAmount = 999_999_999.99m;

    private GoalContribution()
    {
    }

    internal GoalContribution(
        Guid goalId,
        ContributionKind kind,
        decimal amount,
        int year,
        int month,
        string? note,
        DateTime createdAtUtc)
    {
        GoalId = goalId;
        CreatedAtUtc = createdAtUtc;
        Apply(kind, amount, year, month, note);
    }

    public Guid GoalId { get; private set; }

    public ContributionKind Kind { get; private set; }

    public decimal Amount { get; private set; }

    public int Year { get; private set; }

    public int Month { get; private set; }

    public string? Note { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    internal void Apply(ContributionKind kind, decimal amount, int year, int month, string? note)
    {
        if (!Enum.IsDefined(kind))
            throw new DomainException("Contribution kind is invalid.", "invalid_kind");

        if (amount <= 0 || amount > MaxAmount)
            throw new DomainException("Amount must be positive.", "must_be_positive");

        if (year is < 1900 or > 2100)
            throw new DomainException("Year is out of range.", "invalid_year");

        if (month is < 1 or > 12)
            throw new DomainException("Month is out of range.", "invalid_month");

        var trimmedNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        if (trimmedNote is { Length: > MaxNoteLength })
            throw new DomainException("Note exceeds the maximum length.", "max_length");

        Kind = kind;
        Amount = Money.Round(amount);
        Year = year;
        Month = month;
        Note = trimmedNote;
    }
}
