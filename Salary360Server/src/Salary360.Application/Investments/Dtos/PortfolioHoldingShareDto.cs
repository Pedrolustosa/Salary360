using Salary360.Application.Investments.Enums;
using Salary360.Domain.Enums;

namespace Salary360.Application.Investments.Dtos;

public sealed record PortfolioHoldingShareDto(
    Guid InvestmentId,
    string Name,
    InvestmentType Type,
    InvestmentClass Class,
    CategoryColor ColorKey,
    CategoryIcon IconKey,
    decimal CurrentValue,
    decimal SharePercent);
