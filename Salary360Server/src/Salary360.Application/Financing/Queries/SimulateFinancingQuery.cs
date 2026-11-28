using Salary360.Application.Financing.Dtos;
using Salary360.Application.Interfaces.Messaging;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Queries;

public sealed record SimulateFinancingQuery(
    FinancedAssetType AssetType,
    decimal AssetValue,
    decimal DownPayment,
    int TermMonths,
    IReadOnlyList<AmortizationSystem> Systems,
    RateKind RateKind,
    decimal RatePercent,
    decimal InsurancePercentPerMonth,
    decimal MonthlyFee,
    IReadOnlyList<FinancingCostInputDto> Costs,
    IReadOnlyList<FinancingExtraPaymentInputDto> Extras,
    int? FirstInstallmentYear = null,
    int? FirstInstallmentMonth = null,
    bool IncludeIncomeCommitment = false) : IQuery<SimulationResultDto>;
