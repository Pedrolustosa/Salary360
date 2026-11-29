using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
using Salary360.Infrastructure.Events;
using Salary360.Infrastructure.Identity;
using Salary360.Infrastructure.Persistence;
using Salary360.Infrastructure.Seed;

namespace Salary360.UnitTests.Infrastructure;

public sealed class InvestmentsSampleDataSeederTests : IAsyncLifetime
{
    private static readonly DateTimeOffset FixedUtc = new(2026, 11, 15, 12, 0, 0, TimeSpan.Zero);

    private readonly SqliteConnection connection = new("DataSource=:memory:");
    private AppDbContext context = null!;
    private Guid userId;
    private Guid adminId;

    public async Task InitializeAsync()
    {
        await connection.OpenAsync();
        var services = new ServiceCollection().BuildServiceProvider();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;
        context = new AppDbContext(options, new DomainEventDispatcher(services, NullLogger<DomainEventDispatcher>.Instance));
        await context.Database.EnsureCreatedAsync();

        userId = Guid.NewGuid();
        adminId = Guid.NewGuid();
        context.Users.Add(CreateUser(userId, "user@salary360.local", "Standard User"));
        context.Users.Add(CreateUser(adminId, "admin@salary360.local", "Administrator"));
        await context.SaveChangesAsync();

        var current = new DateOnly(FixedUtc.Year, FixedUtc.Month, 1);
        context.SalaryAllocations.Add(new SalaryAllocation(
            userId,
            current.Year,
            current.Month,
            [
                ("Emergency reserve", AllocationLineType.Reserve, 500m, null, null),
                ("Investment ETF", AllocationLineType.Investment, 300m, null, null)
            ],
            FixedUtc.UtcDateTime));
        await context.SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        await context.DisposeAsync();
        await connection.DisposeAsync();
    }

    [Fact]
    public async Task SeedAsync_CreatesFullAndAdminSets()
    {
        var seeder = CreateSeeder();

        await seeder.SeedAsync();

        var userCount = await context.Investments.CountAsync(investment => investment.UserId == userId);
        var adminCount = await context.Investments.CountAsync(investment => investment.UserId == adminId);

        Assert.Equal(6, userCount);
        Assert.Equal(1, adminCount);
        Assert.Contains(
            await context.Investments.Where(investment => investment.UserId == userId).ToListAsync(),
            investment => investment.IsArchived);
        Assert.Contains(
            await context.Investments
                .Include(investment => investment.Valuations)
                .Where(investment => investment.UserId == userId)
                .ToListAsync(),
            investment => investment.Valuations.Count == 0);

        var fixedIncome = await context.Investments
            .Include(investment => investment.Movements)
            .Include(investment => investment.Valuations)
            .SingleAsync(investment => investment.UserId == userId && investment.Name == "CDB Banco Alpha");
        Assert.True(fixedIncome.Movements.Count >= 200);
        Assert.True(fixedIncome.Valuations.Count >= 200);
        Assert.Contains(fixedIncome.Valuations, valuation => valuation.Year == 2010 && valuation.Month == 1);
        Assert.Contains(fixedIncome.Valuations, valuation => valuation.Year == 2026 && valuation.Month == 11);
        Assert.Contains(
            fixedIncome.Movements,
            movement => movement.Kind == MovementKind.Withdrawal && movement.Year == 2014);
    }

    [Fact]
    public async Task SeedAsync_IsIdempotent()
    {
        var seeder = CreateSeeder();

        await seeder.SeedAsync();
        await seeder.SeedAsync();

        Assert.Equal(6, await context.Investments.CountAsync(investment => investment.UserId == userId));
        Assert.Equal(1, await context.Investments.CountAsync(investment => investment.UserId == adminId));
    }

    [Fact]
    public async Task SeedAsync_SkipsWhenUserMissing()
    {
        context.Users.RemoveRange(context.Users);
        await context.SaveChangesAsync();

        var seeder = CreateSeeder();
        await seeder.SeedAsync();

        Assert.Equal(0, await context.Investments.CountAsync());
    }

    private InvestmentsSampleDataSeeder CreateSeeder()
    {
        var settings = Options.Create(new SeedSettings
        {
            Admin = new SeedUserSettings { Email = "admin@salary360.local" },
            User = new SeedUserSettings { Email = "user@salary360.local" },
            SampleData = new SampleDataSeedSettings
            {
                Enabled = true,
                Volume = "medium"
            }
        });

        return new InvestmentsSampleDataSeeder(
            context,
            settings,
            new FixedTimeProvider(FixedUtc),
            NullLogger<InvestmentsSampleDataSeeder>.Instance);
    }

    private static ApplicationUser CreateUser(Guid id, string email, string displayName)
        => new()
        {
            Id = id,
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            EmailConfirmed = true,
            DisplayName = displayName,
            Status = UserStatus.Active,
            SecurityStamp = Guid.NewGuid().ToString("N"),
            ConcurrencyStamp = Guid.NewGuid().ToString("N"),
            CreatedAtUtc = FixedUtc.UtcDateTime
        };

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
