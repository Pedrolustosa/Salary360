using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Interfaces;

public interface IAmortizationStrategyFactory
{
    IAmortizationStrategy Get(AmortizationSystem system);
}
