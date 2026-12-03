using NSubstitute;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Attention.Providers;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Interfaces.Persistence;

namespace Salary360.UnitTests.Application.Dashboard;

public sealed class SalaryAttentionProviderTests
{
    private readonly ISalaryRecordRepository salaryRepository = Substitute.For<ISalaryRecordRepository>();
    private readonly IFinancialProfileRepository profiles = Substitute.For<IFinancialProfileRepository>();
    private readonly SalaryAttentionProvider provider = null!;

    public SalaryAttentionProviderTests()
    {
        profiles.GetByUserIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Salary360.Domain.Entities.FinancialProfile?)null);
        provider = new SalaryAttentionProvider(salaryRepository, profiles);
    }

    [Fact]
    public async Task GetAsync_WhenSalaryExists_ReturnsEmpty()
    {
        var userId = Guid.NewGuid();
        var time = new FixedTimeProvider(new DateTimeOffset(2024, 6, 15, 12, 0, 0, TimeSpan.Zero));
        salaryRepository.GetByCompetenceAsync(userId, 2024, 6, Arg.Any<CancellationToken>())
            .Returns(new Salary360.Domain.Entities.SalaryRecord(userId, 2024, 6, 1000m, null, [], DateTime.UtcNow));

        var items = await provider.GetAsync(new AttentionContext
        {
            UserId = userId,
            Year = 2024,
            Month = 6,
            TimeProvider = time
        });

        Assert.Empty(items);
    }

    [Fact]
    public async Task GetAsync_MissingSalary_CurrentMonth_IsCritical()
    {
        var userId = Guid.NewGuid();
        var time = new FixedTimeProvider(new DateTimeOffset(2024, 6, 15, 12, 0, 0, TimeSpan.Zero));
        salaryRepository.GetByCompetenceAsync(userId, 2024, 6, Arg.Any<CancellationToken>()).Returns((Salary360.Domain.Entities.SalaryRecord?)null);

        var items = await provider.GetAsync(new AttentionContext
        {
            UserId = userId,
            Year = 2024,
            Month = 6,
            TimeProvider = time
        });

        var item = Assert.Single(items);
        Assert.Equal("salary_missing_for_month", item.Code);
        Assert.Equal(AttentionSeverity.Critical, item.Severity);
    }

    [Fact]
    public async Task GetAsync_MissingSalary_OtherMonth_IsWarning()
    {
        var userId = Guid.NewGuid();
        var time = new FixedTimeProvider(new DateTimeOffset(2024, 6, 15, 12, 0, 0, TimeSpan.Zero));
        salaryRepository.GetByCompetenceAsync(userId, 2024, 5, Arg.Any<CancellationToken>()).Returns((Salary360.Domain.Entities.SalaryRecord?)null);

        var items = await provider.GetAsync(new AttentionContext
        {
            UserId = userId,
            Year = 2024,
            Month = 5,
            TimeProvider = time
        });

        Assert.Equal(AttentionSeverity.Warning, Assert.Single(items).Severity);
    }

    [Fact]
    public async Task GetAsync_AlertsPurpose_DefersMissingSalaryBeforeDayFive()
    {
        var userId = Guid.NewGuid();
        var time = new FixedTimeProvider(new DateTimeOffset(2024, 6, 3, 12, 0, 0, TimeSpan.Zero));
        salaryRepository.GetByCompetenceAsync(userId, 2024, 6, Arg.Any<CancellationToken>()).Returns((Salary360.Domain.Entities.SalaryRecord?)null);

        var items = await provider.GetAsync(Context(userId, time, AttentionPurpose.Alerts));

        Assert.Empty(items);
    }

    [Fact]
    public async Task GetAsync_AlertsPurpose_EmitsMissingSalaryFromDayFive()
    {
        var userId = Guid.NewGuid();
        var time = new FixedTimeProvider(new DateTimeOffset(2024, 6, 5, 12, 0, 0, TimeSpan.Zero));
        salaryRepository.GetByCompetenceAsync(userId, 2024, 6, Arg.Any<CancellationToken>()).Returns((Salary360.Domain.Entities.SalaryRecord?)null);

        var items = await provider.GetAsync(Context(userId, time, AttentionPurpose.Alerts));

        Assert.Equal("salary_missing_for_month:2024-06", Assert.Single(items).ReferenceKey);
    }

    [Fact]
    public async Task GetAsync_DashboardPurpose_DoesNotWaitForMissingSalary()
    {
        var userId = Guid.NewGuid();
        var time = new FixedTimeProvider(new DateTimeOffset(2024, 6, 3, 12, 0, 0, TimeSpan.Zero));
        salaryRepository.GetByCompetenceAsync(userId, 2024, 6, Arg.Any<CancellationToken>()).Returns((Salary360.Domain.Entities.SalaryRecord?)null);

        var items = await provider.GetAsync(Context(userId, time, AttentionPurpose.Dashboard));

        Assert.Single(items);
    }

    private static AttentionContext Context(Guid userId, TimeProvider time, AttentionPurpose purpose)
        => new()
        {
            UserId = userId,
            Year = 2024,
            Month = 6,
            TimeProvider = time,
            Purpose = purpose
        };

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}