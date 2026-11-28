using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Requests.Financing;

public sealed record FinancingExtraPaymentRequest(
    decimal Amount,
    ExtraAmortizationEffect Effect,
    int? OffsetMonths = null,
    int? Year = null,
    int? Month = null);
