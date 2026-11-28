using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Financing;

public sealed record SystemSimulationSummaryResponse(
    AmortizationSystem System,
    decimal FinancedAmount,
    decimal UpfrontCosts,
    decimal FirstInstallment,
    decimal LastInstallment,
    int TermMonths,
    decimal TotalInterest,
    decimal TotalInsurance,
    decimal TotalFees,
    decimal TotalPaid,
    decimal CetMonthly,
    decimal CetAnnual,
    decimal? InterestSaved,
    AmortizationScheduleResponse Schedule);
