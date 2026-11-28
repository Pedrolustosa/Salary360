using Salary360.Application.Financing.Dtos;

namespace Salary360.Application.Financing.Interfaces;

public interface IFinancingSimulator
{
    SystemSimulationSummaryDto Simulate(FinancingSimulationRequestDto request);
}
