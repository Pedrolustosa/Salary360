using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Dtos;

public sealed record FinancingExtraPaymentInputDto(
    decimal Amount,
    ExtraAmortizationEffect Effect,
    int? OffsetMonths = null,
    int? Year = null,
    int? Month = null);
