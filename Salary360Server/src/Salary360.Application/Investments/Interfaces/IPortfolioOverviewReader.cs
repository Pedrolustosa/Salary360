using Salary360.Application.Investments.Dtos;

namespace Salary360.Application.Investments.Interfaces;

public interface IPortfolioOverviewReader
{
    Task<PortfolioOverviewDto> GetAsync(Guid userId, CancellationToken cancellationToken = default);
}