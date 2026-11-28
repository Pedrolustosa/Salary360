using Salary360.Application.Financing.Dtos;

namespace Salary360.Application.Financing.Interfaces;

public interface IFinancingComparer
{
    FinancingComparisonDto Compare(
        SystemSimulationSummaryDto? sac,
        SystemSimulationSummaryDto? price);
}
