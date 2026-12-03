namespace Salary360.Application.Profile.Dtos;

public sealed record ProfileIndicatorsDto(
    int Year,
    int Month,
    bool IsDefault,
    LevelIndicatorDto? EmergencyReserve,
    LevelIndicatorDto? SavingsRate,
    AdherenceDto? BudgetAdherence,
    IReadOnlyList<string> OmittedIndicators);
