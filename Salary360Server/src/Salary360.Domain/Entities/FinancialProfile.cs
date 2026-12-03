using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Domain.Entities;

public sealed class FinancialProfile : AggregateRoot
{
    public const int MinEmergencyReserveMonths = 1;
    public const int MaxEmergencyReserveMonths = 24;
    public const int DefaultEmergencyReserveMonths = 6;
    public const decimal MinSavingsRatePercent = 0m;
    public const decimal MaxSavingsRatePercent = 100m;
    public const decimal DefaultSavingsRatePercent = 20m;
    public const decimal FiftyNeedsPercent = 50m;
    public const decimal FiftyWantsPercent = 30m;
    public const decimal FiftyFuturePercent = 20m;
    public const int MinPayday = 1;
    public const int MaxPayday = 31;
    public const int DefaultPayday = 5;
    public const int MinHorizonMonths = 1;
    public const int MaxHorizonMonths = 60;
    public const int DefaultHorizonMonths = 12;
    public const decimal MinAnnualRatePercent = -100m;
    public const decimal MaxAnnualRatePercent = 1000m;
    public const int DefaultDashboardMonthWindow = 6;
    public const int MaxNotesLength = 500;

    public static readonly int[] AllowedDashboardMonths = [3, 6, 12];

    private FinancialProfile()
    {
    }

    public Guid UserId { get; private set; }

    public int EmergencyReserveMonths { get; private set; }

    public decimal TargetSavingsRatePercent { get; private set; }

    public AllocationModel AllocationModel { get; private set; }

    public decimal NeedsPercent { get; private set; }

    public decimal WantsPercent { get; private set; }

    public decimal FuturePercent { get; private set; }

    public int SalaryPayday { get; private set; }

    public int DefaultSimulatorHorizonMonths { get; private set; }

    public decimal? DefaultInvestmentAnnualRatePercent { get; private set; }

    public bool PrivacyMode { get; private set; }

    public int DefaultDashboardMonths { get; private set; }

    public string? Notes { get; private set; }

    public Guid? EmergencyGoalId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public static FinancialProfile Create(
        Guid userId,
        int emergencyReserveMonths,
        decimal targetSavingsRatePercent,
        AllocationModel allocationModel,
        decimal needsPercent,
        decimal wantsPercent,
        decimal futurePercent,
        int salaryPayday,
        int defaultSimulatorHorizonMonths,
        decimal? defaultInvestmentAnnualRatePercent,
        bool privacyMode,
        int defaultDashboardMonths,
        string? notes,
        Guid? emergencyGoalId,
        DateTime now)
    {
        var profile = new FinancialProfile
        {
            UserId = userId,
            CreatedAtUtc = now
        };
        profile.Apply(
            emergencyReserveMonths,
            targetSavingsRatePercent,
            allocationModel,
            needsPercent,
            wantsPercent,
            futurePercent,
            salaryPayday,
            defaultSimulatorHorizonMonths,
            defaultInvestmentAnnualRatePercent,
            privacyMode,
            defaultDashboardMonths,
            notes,
            emergencyGoalId,
            now);
        return profile;
    }

    public void Update(
        int emergencyReserveMonths,
        decimal targetSavingsRatePercent,
        AllocationModel allocationModel,
        decimal needsPercent,
        decimal wantsPercent,
        decimal futurePercent,
        int salaryPayday,
        int defaultSimulatorHorizonMonths,
        decimal? defaultInvestmentAnnualRatePercent,
        bool privacyMode,
        int defaultDashboardMonths,
        string? notes,
        Guid? emergencyGoalId,
        DateTime now)
        => Apply(
            emergencyReserveMonths,
            targetSavingsRatePercent,
            allocationModel,
            needsPercent,
            wantsPercent,
            futurePercent,
            salaryPayday,
            defaultSimulatorHorizonMonths,
            defaultInvestmentAnnualRatePercent,
            privacyMode,
            defaultDashboardMonths,
            notes,
            emergencyGoalId,
            now);

    public static decimal RoundPercent(decimal value)
        => Math.Round(value, 2, MidpointRounding.ToEven);

    public static bool PercentsSumTo100(decimal needs, decimal wants, decimal future)
        => RoundPercent(needs) + RoundPercent(wants) + RoundPercent(future) == 100m;

    public static int EffectivePayday(int salaryPayday, int year, int month)
    {
        var days = DateTime.DaysInMonth(year, month);
        return Math.Min(salaryPayday, days);
    }

    private void Apply(
        int emergencyReserveMonths,
        decimal targetSavingsRatePercent,
        AllocationModel allocationModel,
        decimal needsPercent,
        decimal wantsPercent,
        decimal futurePercent,
        int salaryPayday,
        int defaultSimulatorHorizonMonths,
        decimal? defaultInvestmentAnnualRatePercent,
        bool privacyMode,
        int defaultDashboardMonths,
        string? notes,
        Guid? emergencyGoalId,
        DateTime now)
    {
        if (emergencyReserveMonths is < MinEmergencyReserveMonths or > MaxEmergencyReserveMonths)
            throw new DomainException("Emergency reserve months are out of range.", "out_of_range");

        var savings = RoundPercent(targetSavingsRatePercent);
        if (savings is < MinSavingsRatePercent or > MaxSavingsRatePercent)
            throw new DomainException("Target savings rate is out of range.", "out_of_range");

        if (!Enum.IsDefined(allocationModel))
            throw new DomainException("Allocation model is invalid.", "invalid_allocation_model");

        decimal needs;
        decimal wants;
        decimal future;
        if (allocationModel == AllocationModel.FiftyThirtyTwenty)
        {
            needs = FiftyNeedsPercent;
            wants = FiftyWantsPercent;
            future = FiftyFuturePercent;
        }
        else
        {
            needs = RoundPercent(needsPercent);
            wants = RoundPercent(wantsPercent);
            future = RoundPercent(futurePercent);
            if (needs is < 0 or > 100 || wants is < 0 or > 100 || future is < 0 or > 100)
                throw new DomainException("Allocation percents are out of range.", "out_of_range");
            if (!PercentsSumTo100(needs, wants, future))
                throw new DomainException("Allocation percents must sum to 100.", "percents_must_sum_100");
        }

        if (salaryPayday is < MinPayday or > MaxPayday)
            throw new DomainException("Payday is invalid.", "invalid_payday");

        if (defaultSimulatorHorizonMonths is < MinHorizonMonths or > MaxHorizonMonths)
            throw new DomainException("Simulator horizon is out of range.", "out_of_range");

        decimal? annualRate = null;
        if (defaultInvestmentAnnualRatePercent is not null)
        {
            annualRate = Math.Round(defaultInvestmentAnnualRatePercent.Value, 2, MidpointRounding.ToEven);
            if (annualRate is < MinAnnualRatePercent or > MaxAnnualRatePercent)
                throw new DomainException("Investment rate is out of range.", "out_of_range");
        }

        if (!AllowedDashboardMonths.Contains(defaultDashboardMonths))
            throw new DomainException("Dashboard window is invalid.", "invalid_dashboard_months");

        var trimmedNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        if (trimmedNotes is not null && trimmedNotes.Length > MaxNotesLength)
            throw new DomainException("Notes are too long.", "notes_too_long");

        EmergencyReserveMonths = emergencyReserveMonths;
        TargetSavingsRatePercent = savings;
        AllocationModel = allocationModel;
        NeedsPercent = needs;
        WantsPercent = wants;
        FuturePercent = future;
        SalaryPayday = salaryPayday;
        DefaultSimulatorHorizonMonths = defaultSimulatorHorizonMonths;
        DefaultInvestmentAnnualRatePercent = annualRate;
        PrivacyMode = privacyMode;
        DefaultDashboardMonths = defaultDashboardMonths;
        Notes = trimmedNotes;
        EmergencyGoalId = emergencyGoalId;
        UpdatedAtUtc = now;
    }
}
