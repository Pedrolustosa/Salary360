using Salary360.Domain.Enums;

namespace Salary360.API.Contracts.Responses.Financing;

public sealed record FinancingProposalRankingResponse(
    Guid ProposalId,
    string Institution,
    AmortizationSystem AmortizationSystem,
    decimal FirstInstallment,
    decimal CetAnnual,
    decimal TotalCost,
    int RankByCet,
    int RankByTotalCost);
