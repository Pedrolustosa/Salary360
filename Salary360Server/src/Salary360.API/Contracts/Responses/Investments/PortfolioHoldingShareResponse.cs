using Salary360.Application.Investments.Enums;
using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Investments;

public sealed record PortfolioHoldingShareResponse(
    Guid InvestmentId,
    string Name,
    InvestmentType Type,
    InvestmentClass Class,
    CategoryColor ColorKey,
    CategoryIcon IconKey,
    decimal CurrentValue,
    decimal SharePercent);
