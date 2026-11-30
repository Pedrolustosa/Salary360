using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Dtos;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Interfaces.Identity;

namespace Salary360.UnitTests.Application.Dashboard;

public sealed class AttentionOrchestratorTests
{
    private readonly ICurrentUserPermissions permissions = Substitute.For<ICurrentUserPermissions>();

    public AttentionOrchestratorTests()
        => permissions.HasPermission(Arg.Any<string>()).Returns(true);

    [Fact]
    public async Task CollectAsync_ReturnsAtMostEightItems()
    {
        var providers = Enumerable.Range(1, 10)
            .Select(index => StubProvider(index, AttentionSeverity.Info, $"code_{index}"))
            .Cast<IAttentionProvider>()
            .ToList();

        var orchestrator = new AttentionOrchestrator(providers, permissions, NullLogger<AttentionOrchestrator>.Instance);

        var items = await orchestrator.CollectAsync(Context());

        Assert.Equal(8, items.Count);
    }

    [Fact]
    public async Task CollectAsync_OrdersBySeverityDescending()
    {
        var providers = new IAttentionProvider[]
        {
            StubProvider(1, AttentionSeverity.Info, "info", 30),
            StubProvider(2, AttentionSeverity.Critical, "critical", 10),
            StubProvider(3, AttentionSeverity.Warning, "warning", 20)
        };

        var orchestrator = new AttentionOrchestrator(providers, permissions, NullLogger<AttentionOrchestrator>.Instance);

        var items = await orchestrator.CollectAsync(Context());

        Assert.Equal(["critical", "warning", "info"], items.Select(item => item.Code));
    }

    [Fact]
    public async Task CollectAsync_IgnoresFailingProvider()
    {
        var good = StubProvider(1, AttentionSeverity.Warning, "ok");
        var bad = Substitute.For<IAttentionProvider>();
        bad.GetOrder().Returns(2);
        bad.GetRequiredPermission().Returns(string.Empty);
        bad.GetAsync(Arg.Any<AttentionContext>(), Arg.Any<CancellationToken>())
            .Returns<Task<IReadOnlyList<AttentionItemDto>>>(_ => throw new InvalidOperationException("boom"));

        var orchestrator = new AttentionOrchestrator([good, bad], permissions, NullLogger<AttentionOrchestrator>.Instance);

        var items = await orchestrator.CollectAsync(Context());

        Assert.Single(items);
        Assert.Equal("ok", items[0].Code);
    }

    [Fact]
    public async Task CollectAsync_SkipsProviderWithoutPermission()
    {
        permissions.HasPermission("Goals.View").Returns(false);
        var goals = Substitute.For<IAttentionProvider>();
        goals.GetOrder().Returns(5);
        goals.GetRequiredPermission().Returns("Goals.View");
        goals.GetAsync(Arg.Any<AttentionContext>(), Arg.Any<CancellationToken>())
            .Returns([new AttentionItemDto("goal_behind", AttentionSeverity.Warning, 5, new Dictionary<string, object>(), "goals", null)]);

        var ok = StubProvider(1, AttentionSeverity.Info, "allowed");

        var orchestrator = new AttentionOrchestrator([goals, ok], permissions, NullLogger<AttentionOrchestrator>.Instance);

        var items = await orchestrator.CollectAsync(Context());

        Assert.Single(items);
        Assert.Equal("allowed", items[0].Code);
    }

    private static IAttentionProvider StubProvider(int order, AttentionSeverity severity, string code, int? explicitOrder = null)
    {
        var provider = Substitute.For<IAttentionProvider>();
        provider.GetOrder().Returns(order);
        provider.GetRequiredPermission().Returns(string.Empty);
        provider.GetAsync(Arg.Any<AttentionContext>(), Arg.Any<CancellationToken>())
            .Returns([new AttentionItemDto(code, severity, explicitOrder ?? order, new Dictionary<string, object>(), null, null)]);
        return provider;
    }

    private static AttentionContext Context()
        => new()
        {
            UserId = Guid.NewGuid(),
            Year = 2024,
            Month = 6,
            TimeProvider = TimeProvider.System
        };
}