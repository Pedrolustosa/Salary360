using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Financing;

public sealed record FinancingExtraPaymentResponse(
    Guid Id,
    int Year,
    int Month,
    decimal Amount,
    ExtraAmortizationEffect Effect,
    DateTime CreatedAtUtc);
