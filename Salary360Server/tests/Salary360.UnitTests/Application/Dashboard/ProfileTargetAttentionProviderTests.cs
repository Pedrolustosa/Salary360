using NSubstitute;
using Salary360.Application.Alerts.Interfaces;
using Salary360.Application.Common;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Attention.Providers;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Application.Profile.Dtos;
using Salary360.Application.Profile.Interfaces;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Dashboard;

public sealed class ProfileTargetAttentionProviderTests
{
    private readonly IFinancialProfileRepository profiles = Substitute.For<IFinancialProfileRepository>();
    private readonly IProfileIndicatorCalculator calculator = Substitute.For<IProfileIndicatorCalculator>();
    private readonly IUserPermissionReader permissions = Substitute.For<IUserPermissionReader>();
    private readonly ProfileTargetAttentionProvider provider;
    private readonly Guid userId = Guid.NewGuid();

    public ProfileTargetAttentionProviderTests()
    {
        permissions.HasPermissionAsync(Arg.Any<Guid>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(true);
        provider = new ProfileTargetAttentionProvider(profiles, calculator, permissions);
    }

    [Fact]
    public async Task NoSavedProfile_EmitsNothing()
    {
        profiles.GetByUserIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns((FinancialProfile?)null);

        var items = await provider.GetAsync(Context());

        Assert.Empty(items);
    }

    [Fact]
    public async Task ReserveBelow_AndTwoSavingsMonths_EmitBoth()
    {
        profiles.GetByUserIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(SavedProfile());
        calculator.CalculateAsync(userId, Arg.Any<int>(), Arg.Any<int>(), Arg.Any<IReadOnlySet<string>>(), Arg.Any<CancellationToken>())
            .Returns(Indicators(TargetStatus.Below, IndicatorState.Ready));

        var items = await provider.GetAsync(Context());

        Assert.Contains(items, item => item.Code == "emergency_reserve_below");
        Assert.Contains(items, item => item.Code == "savings_rate_below");
    }

    [Fact]
    public async Task PreviousInsufficientSavings_DoesNotCount()
    {
        profiles.GetByUserIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(SavedProfile());
        calculator.CalculateAsync(userId, 2026, 5, Arg.Any<IReadOnlySet<string>>(), Arg.Any<CancellationToken>())
            .Returns(Indicators(TargetStatus.Below, IndicatorState.Ready));
        calculator.CalculateAsync(userId, 2026, 4, Arg.Any<IReadOnlySet<string>>(), Arg.Any<CancellationToken>())
            .Returns(Indicators(null, IndicatorState.InsufficientData));

        var items = await provider.GetAsync(Context());

        Assert.DoesNotContain(items, item => item.Code == "savings_rate_below");
        Assert.Contains(items, item => item.Code == "emergency_reserve_below");
    }

    private AttentionContext Context()
        => new()
        {
            UserId = userId,
            Year = 2026,
            Month = 5,
            TimeProvider = TimeProvider.System,
            Purpose = AttentionPurpose.Alerts
        };

    private FinancialProfile SavedProfile()
        => FinancialProfile.Create(
            userId, 6, 20m, AllocationModel.FiftyThirtyTwenty, 0m, 0m, 0m, 5, 12, null, false, 6, null, null,
            new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc));

    private static ProfileIndicatorsDto Indicators(TargetStatus? status, IndicatorState state)
        => new(
            2026,
            5,
            false,
            new LevelIndicatorDto(state, 3m, 6m, status),
            new LevelIndicatorDto(state, 10m, 20m, status),
            null,
            []);
}
