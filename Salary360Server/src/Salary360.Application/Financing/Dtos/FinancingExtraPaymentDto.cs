using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Dtos;

public sealed record FinancingExtraPaymentDto(
    Guid Id,
    int Year,
    int Month,
    decimal Amount,
    ExtraAmortizationEffect Effect,
    DateTime CreatedAtUtc);
