using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Requests.Financing;

public sealed record AddFinancingExtraPaymentRequest(
    int Year,
    int Month,
    decimal Amount,
    ExtraAmortizationEffect Effect);
