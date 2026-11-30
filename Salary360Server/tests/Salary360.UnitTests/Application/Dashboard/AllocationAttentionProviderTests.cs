using NSubstitute;
using Salary360.Application.Allocations.Dtos;
using Salary360.Application.Allocations.Interfaces;
using Salary360.Application.Dashboard.Attention;
using Salary360.Application.Dashboard.Attention.Providers;
using Salary360.Application.Dashboard.Enums;
using Salary360.Application.Expenses.Dtos;
using Salary360.Application.Expenses.Interfaces;
using Salary360.Application.Interfaces.Persistence;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Application.Dashboard;

public sealed class AllocationAttentionProviderTests
{
    private readonly IAllocationCompetenceReader allocationReader = Substitute.For<IAllocationCompetenceReader>();
    private readonly IExpenseMonthTotalsReader expenseReader = Substitute.For<IExpenseMonthTotalsReader>();
    private readonly ISalaryRecordRepository salaryRepository = Substitute.For<ISalaryRecordRepository>();
    private readonly AllocationAttentionProvider provider;

    public AllocationAttentionProviderTests()
        => provider = new AllocationAttentionProvider(allocationReader, expenseReader, salaryRepository);

    [Fact]
    public async Task GetAsync_MissingAllocation_ReturnsWarning()
    {
        var userId = Guid.NewGuid();
        allocationReader.GetByCompetenceAsync(userId, 2024, 6, Arg.Any<CancellationToken>())
            .Returns((SalaryAllocationDto?)null);

        var item = Assert.Single(await provider.GetAsync(Context(userId, 2024, 6)));

        Assert.Equal("allocation_missing", item.Code);
        Assert.Equal(AttentionSeverity.Warning, item.Severity);
    }

    [Fact]
    public async Task GetAsync_Deficit_ReturnsCritical()
    {
        var userId = Guid.NewGuid();
        const int year = 2024;
        const int month = 6;
        allocationReader.GetByCompetenceAsync(userId, year, month, Arg.Any<CancellationToken>()).Returns(
            new SalaryAllocationDto(Guid.NewGuid(), year, month, 0m, 1500m, 1500m, [], DateTime.UtcNow, DateTime.UtcNow));
        salaryRepository.GetByCompetenceAsync(userId, year, month, Arg.Any<CancellationToken>()).Returns(
            new SalaryRecord(userId, year, month, 2000m, null, [], DateTime.UtcNow));
        expenseReader.GetMonthSummaryAsync(userId, year, month, Arg.Any<CancellationToken>()).Returns(
            new ExpenseMonthSummaryDto(1000m, 500m, 1500m, 0m, 1500m, 2, [], true, 2000m, 75m, 500m));

        var item = Assert.Single(await provider.GetAsync(Context(userId, year, month)));

        Assert.Equal("allocation_deficit", item.Code);
        Assert.Equal(AttentionSeverity.Critical, item.Severity);
    }

    [Fact]
    public async Task GetAsync_Surplus_ReturnsInfo()
    {
        var userId = Guid.NewGuid();
        const int year = 2024;
        const int month = 6;
        allocationReader.GetByCompetenceAsync(userId, year, month, Arg.Any<CancellationToken>()).Returns(
            new SalaryAllocationDto(Guid.NewGuid(), year, month, 100m, 0m, 100m, [], DateTime.UtcNow, DateTime.UtcNow));
        salaryRepository.GetByCompetenceAsync(userId, year, month, Arg.Any<CancellationToken>()).Returns(
            new SalaryRecord(userId, year, month, 3000m, null, [], DateTime.UtcNow));
        expenseReader.GetMonthSummaryAsync(userId, year, month, Arg.Any<CancellationToken>()).Returns(
            new ExpenseMonthSummaryDto(500m, 0m, 500m, 500m, 0m, 1, [], true, 3000m, 16.67m, 2500m));

        var item = Assert.Single(await provider.GetAsync(Context(userId, year, month)));

        Assert.Equal("allocation_surplus", item.Code);
        Assert.Equal(AttentionSeverity.Info, item.Severity);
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