using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Requests.Investments;

public sealed record CreateInvestmentRequest(
    string Name,
    InvestmentType Type,
    string? Institution,
    CategoryColor ColorKey,
    CategoryIcon IconKey,
    string? Notes);
