using NSubstitute;
using Salary360.Application.Allocations.Dtos;
using Salary360.Application.Allocations.Interfaces;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Attention.Providers;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Goals;
using Salary360.Application.Goals.Services;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Dashboard;

public sealed class GoalsAttentionProviderTests
{
    private readonly IGoalRepository goalRepository = Substitute.For<IGoalRepository>();
    private readonly IAllocationCompetenceReader allocationReader = Substitute.For<IAllocationCompetenceReader>();
    private readonly GoalMetricsBuilder metricsBuilder = new(new GoalProgressCalculator(), new GoalPaceEvaluator(), new GoalProjectionCalculator());
    private readonly GoalsAttentionProvider provider;

    public GoalsAttentionProviderTests()
        => provider = new GoalsAttentionProvider(goalRepository, allocationReader, metricsBuilder);

    [Fact]
    public async Task GetAsync_OverdueGoal_ReturnsCritical()
    {
        var userId = Guid.NewGuid();
        const int year = 2025;
        const int month = 2;
        var goal = new Goal(userId, "Trip", GoalType.Other, 1000m, 0m, 2024, 1, 2024, 12,
            CategoryColor.Blue, CategoryIcon.Sparkles, null, DateTime.UtcNow);
        goalRepository.ListActiveForOverviewAsync(userId, Arg.Any<CancellationToken>()).Returns([goal]);
        allocationReader.GetByCompetenceAsync(userId, year, month, Arg.Any<CancellationToken>())
            .Returns((SalaryAllocationDto?)null);

        var item = Assert.Single(await provider.GetAsync(Context(userId, year, month)), i => i.Code == "goal_overdue");

        Assert.Equal(AttentionSeverity.Critical, item.Severity);
    }

    [Fact]
    public async Task GetAsync_BehindGoal_ReturnsWarning()
    {
        var userId = Guid.NewGuid();
        const int year = 2024;
        const int month = 6;
        var goal = new Goal(userId, "Fund", GoalType.EmergencyFund, 1000m, 0m, 2024, 1, 2024, 12,
            CategoryColor.Green, CategoryIcon.Banknotes, null, DateTime.UtcNow);
        var tolerance = Money.Round(1000m * GoalPaceConstants.ToleranceRatio);
        var behindSaved = 500m - tolerance - 0.01m;
        goal.AddContribution(ContributionKind.Deposit, behindSaved, 2024, 5, null, DateTime.UtcNow);
        goalRepository.ListActiveForOverviewAsync(userId, Arg.Any<CancellationToken>()).Returns([goal]);
        allocationReader.GetByCompetenceAsync(userId, year, month, Arg.Any<CancellationToken>())
            .Returns((SalaryAllocationDto?)null);

        var item = Assert.Single(await provider.GetAsync(Context(userId, year, month)), i => i.Code == "goal_behind");

        Assert.Equal(AttentionSeverity.Warning, item.Severity);
    }

    [Fact]
    public async Task GetAsync_PendingContribution_ReturnsInfo()
    {
        var userId = Guid.NewGuid();
        const int year = 2024;
        const int month = 6;
        var goalId = Guid.NewGuid();
        var goal = new Goal(userId, "Reserve", GoalType.EmergencyFund, 5000m, 500m, 2024, 1, 2025, 12,
            CategoryColor.Green, CategoryIcon.Banknotes, null, DateTime.UtcNow);
        goalRepository.ListActiveForOverviewAsync(userId, Arg.Any<CancellationToken>()).Returns([goal]);
        allocationReader.GetByCompetenceAsync(userId, year, month, Arg.Any<CancellationToken>()).Returns(
            new SalaryAllocationDto(Guid.NewGuid(), year, month, 400m, 0m, 400m,
            [new AllocationLineDto(Guid.NewGuid(), "Goal", AllocationLineType.Reserve, 400m, 0, goal.Id, "Reserve", null, null)],
            DateTime.UtcNow, DateTime.UtcNow));

        var item = Assert.Single(await provider.GetAsync(Context(userId, year, month)), i => i.Code == "goal_pending_contribution");

        Assert.Equal(AttentionSeverity.Info, item.Severity);
        Assert.Equal(400m, item.Params["pending"]);
    }

    private static AttentionContext Context(Guid userId, int year, int month)
        => new()
        {
            UserId = userId,
            Year = year,
            Month = month,
            TimeProvider = TimeProvider.System
        };
}