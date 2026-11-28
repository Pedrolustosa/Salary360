using Salary360.Application.Financing.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Services;

public sealed class AmortizationStrategyFactory(IRateCalculator rateCalculator) : IAmortizationStrategyFactory
{
    private readonly SacAmortizationStrategy sac = new();
    private readonly PriceAmortizationStrategy price = new(rateCalculator);

    public IAmortizationStrategy Get(AmortizationSystem system)
        => system switch
        {
            AmortizationSystem.Sac => sac,
            AmortizationSystem.Price => price,
            _ => throw new DomainException("Invalid amortization system.", "invalid_system")
        };
}
