using Microsoft.Extensions.Options;
using NSubstitute;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Attention.Providers;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Application.Settings;

namespace Salary360.UnitTests.Application.Dashboard;

public sealed class FinancingAttentionProviderTests
{
    private readonly IContractedFinancingSnapshotReader snapshotReader = Substitute.For<IContractedFinancingSnapshotReader>();
    private readonly FinancingAttentionProvider provider;

    public FinancingAttentionProviderTests()
        => provider = new FinancingAttentionProvider(snapshotReader, Options.Create(new FinancingSettings()));

    [Fact]
    public async Task GetAsync_NoContractedPlans_ReturnsEmpty()
    {
        var userId = Guid.NewGuid();
        snapshotReader.GetAsync(userId, 2024, 6, Arg.Any<CancellationToken>())
            .Returns(new ContractedFinancingSnapshotDto(0m, 0m, null, null, 0, []));

        Assert.Empty(await provider.GetAsync(Context(userId)));
    }

    [Fact]
    public async Task GetAsync_InstallmentThisMonth_ReturnsInfo()
    {
        var userId = Guid.NewGuid();
        snapshotReader.GetAsync(userId, 2024, 6, Arg.Any<CancellationToken>())
            .Returns(new ContractedFinancingSnapshotDto(10000m, 850m, 20m, 4000m, 1, []));

        var item = Assert.Single(await provider.GetAsync(Context(userId)), i => i.Code == "installment_this_month");

        Assert.Equal(AttentionSeverity.Info, item.Severity);
        Assert.Equal(850m, item.Params["total"]);
    }

    [Fact]
    public async Task GetAsync_InstallmentAboveLimit_ReturnsWarning()
    {
        var userId = Guid.NewGuid();
        snapshotReader.GetAsync(userId, 2024, 6, Arg.Any<CancellationToken>())
            .Returns(new ContractedFinancingSnapshotDto(10000m, 1500m, 31m, 4800m, 1, []));

        var item = Assert.Single(await provider.GetAsync(Context(userId)), i => i.Code == "installment_above_limit");

        Assert.Equal(AttentionSeverity.Warning, item.Severity);
        Assert.Equal(31m, item.Params["percent"]);
        Assert.Equal(30m, item.Params["limit"]);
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