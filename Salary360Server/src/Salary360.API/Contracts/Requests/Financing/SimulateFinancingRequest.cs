using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Requests.Financing;

public sealed record SimulateFinancingRequest(
    FinancedAssetType AssetType,
    decimal AssetValue,
    decimal DownPayment,
    int TermMonths,
    IReadOnlyList<AmortizationSystem> Systems,
    RateKind RateKind,
    decimal RatePercent,
    decimal InsurancePercentPerMonth = 0m,
    decimal MonthlyFee = 0m,
    IReadOnlyList<FinancingCostRequest>? Costs = null,
    IReadOnlyList<FinancingExtraPaymentRequest>? Extras = null,
    int? FirstInstallmentYear = null,
    int? FirstInstallmentMonth = null,
    bool IncludeIncomeCommitment = false);
