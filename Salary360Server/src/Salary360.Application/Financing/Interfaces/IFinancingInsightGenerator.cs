using Salary360.Application.Financing.Dtos;

namespace Salary360.Application.Financing.Interfaces;

public interface IFinancingInsightGenerator
{
    IReadOnlyList<FinancingInsightDto> Generate(
        IReadOnlyList<SystemSimulationSummaryDto> systems,
        FinancingComparisonDto? comparison,
        IncomeCommitmentDto? incomeCommitment,
        decimal assetValue,
        decimal downPayment,
        decimal recommendedIncomeCommitmentPercent);
}
