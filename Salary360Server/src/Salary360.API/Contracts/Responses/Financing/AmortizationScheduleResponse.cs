namespace Salary360.API.Contracts.Responses.Financing;

public sealed record AmortizationScheduleResponse(
    IReadOnlyList<AmortizationScheduleRowResponse> Schedule,
    IReadOnlyList<AmortizationScheduleRowResponse>? BaselineSchedule,
    decimal TotalInterest,
    decimal TotalInsurance,
    decimal TotalFees,
    decimal TotalPaid,
    decimal? InterestSaved);
