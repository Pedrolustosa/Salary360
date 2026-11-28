namespace Salary360.Application.Financing.Dtos;

public sealed record AmortizationScheduleResultDto(
    IReadOnlyList<AmortizationScheduleRowDto> Schedule,
    IReadOnlyList<AmortizationScheduleRowDto>? BaselineSchedule,
    decimal TotalInterest,
    decimal TotalInsurance,
    decimal TotalFees,
    decimal TotalPaid,
    decimal? InterestSaved);
