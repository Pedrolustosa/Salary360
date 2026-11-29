using Salary360.Application.Investments.Dtos;
using Salary360.Domain.Entities;

namespace Salary360.Application.Investments.Interfaces;

public interface IPortfolioCompositionCalculator
{
    IReadOnlyList<PortfolioCompositionSliceDto> ByClass(IReadOnlyList<Investment> investments);

    IReadOnlyList<PortfolioCompositionSliceDto> ByType(IReadOnlyList<Investment> investments);

    IReadOnlyList<PortfolioHoldingShareDto> HoldingShares(IReadOnlyList<Investment> investments);
}
