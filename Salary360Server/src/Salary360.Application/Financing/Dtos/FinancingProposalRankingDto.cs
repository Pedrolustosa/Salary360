using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Dtos;

public sealed record FinancingProposalRankingDto(
    Guid ProposalId,
    string Institution,
    AmortizationSystem AmortizationSystem,
    decimal FirstInstallment,
    decimal CetAnnual,
    decimal TotalCost,
    int RankByCet,
    int RankByTotalCost);
