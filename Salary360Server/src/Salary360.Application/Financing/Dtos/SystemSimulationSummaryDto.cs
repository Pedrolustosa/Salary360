using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Dtos;

public sealed record SystemSimulationSummaryDto(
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
    AmortizationScheduleResultDto Schedule);
