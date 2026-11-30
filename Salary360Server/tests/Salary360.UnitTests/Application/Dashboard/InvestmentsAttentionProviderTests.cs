using NSubstitute;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Attention.Providers;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Investments.Dtos;
using Salary360.Application.Investments.Enums;
using Salary360.Application.Investments.Interfaces;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Dashboard;

public sealed class InvestmentsAttentionProviderTests
{
    private readonly IPortfolioOverviewReader portfolioReader = Substitute.For<IPortfolioOverviewReader>();
    private readonly InvestmentsAttentionProvider provider;

    public InvestmentsAttentionProviderTests()
        => provider = new InvestmentsAttentionProvider(portfolioReader);

    [Fact]
    public async Task GetAsync_NoContribution_ReturnsWarning()
    {
        var userId = Guid.NewGuid();
        portfolioReader.GetAsync(userId, Arg.Any<CancellationToken>()).Returns(new PortfolioOverviewDto(
            1, 1000m, 1100m, 100m, 10m, false, [], [], [], 0m, 200m, null, false, []));

        var item = Assert.Single(await provider.GetAsync(Context(userId)));

        Assert.Equal("no_investment_contribution", item.Code);
        Assert.Equal(AttentionSeverity.Warning, item.Severity);
    }

    [Fact]
    public async Task GetAsync_ConcentrationAtThreshold_ReturnsInfo()
    {
        var userId = Guid.NewGuid();
        var holdings = new List<PortfolioHoldingShareDto>
        {
            new(Guid.NewGuid(), "Fund A", InvestmentType.Funds, InvestmentClass.VariableIncome, CategoryColor.Blue, CategoryIcon.Banknotes, 5000m, 50m),
            new(Guid.NewGuid(), "Fund B", InvestmentType.Funds, InvestmentClass.VariableIncome, CategoryColor.Green, CategoryIcon.Banknotes, 5000m, 50m)
        };
        portfolioReader.GetAsync(userId, Arg.Any<CancellationToken>()).Returns(new PortfolioOverviewDto(
            2, 10000m, 10000m, 0m, 0m, false, [], [], holdings, 100m, 0m, null, false, []));

        var item = Assert.Single(await provider.GetAsync(Context(userId)), i => i.Code == "portfolio_concentration");

        Assert.Equal(AttentionSeverity.Info, item.Severity);
        Assert.Equal(50m, item.Params["percent"]);
    }

    private static AttentionContext Context(Guid userId)
        => new()
        {
            UserId = userId,
            Year = 2024,
            Month = 6,
            TimeProvider = TimeProvider.System
        };
}