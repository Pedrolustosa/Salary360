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

public sealed class FinancialProfileSampleDataSeederTests : IAsyncLifetime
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
        context.Users.Add(CreateUser(userId, "user@salary360.local"));
        context.Users.Add(CreateUser(adminId, "admin@salary360.local"));
        context.ExpenseCategories.Add(new ExpenseCategory(userId, null, "housing", CategoryColor.Blue, CategoryIcon.Home, FixedUtc.UtcDateTime));
        context.ExpenseCategories.Add(new ExpenseCategory(userId, null, "taxes", CategoryColor.Slate, CategoryIcon.ReceiptPercent, FixedUtc.UtcDateTime));
        await context.SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        await context.DisposeAsync();
        await connection.DisposeAsync();
    }

    [Fact]
    public async Task SeedTwice_CreatesOneProfile_AndLeavesAdminWithoutOne()
    {
        var seeder = CreateSeeder();
        await seeder.SeedAsync();
        await seeder.SeedAsync();

        var profiles = await context.FinancialProfiles.AsNoTracking().ToListAsync();
        Assert.Single(profiles);
        Assert.Equal(userId, profiles[0].UserId);
        Assert.Equal(AllocationModel.FiftyThirtyTwenty, profiles[0].AllocationModel);
        Assert.Equal(6, profiles[0].EmergencyReserveMonths);
        Assert.Equal(20m, profiles[0].TargetSavingsRatePercent);
        Assert.Equal(1, await context.CategoryBudgetGroups.CountAsync());
        Assert.DoesNotContain(profiles, profile => profile.UserId == adminId);
    }

    private FinancialProfileSampleDataSeeder CreateSeeder()
    {
        var settings = Options.Create(new SeedSettings
        {
            Admin = new SeedUserSettings { Email = "admin@salary360.local" },
            User = new SeedUserSettings { Email = "user@salary360.local" },
            SampleData = new SampleDataSeedSettings { Enabled = true, Volume = "medium" }
        });
        return new FinancialProfileSampleDataSeeder(
            context,
            settings,
            new FixedTimeProvider(FixedUtc),
            NullLogger<FinancialProfileSampleDataSeeder>.Instance);
    }

    private static ApplicationUser CreateUser(Guid id, string email)
        => new()
        {
            Id = id,
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            EmailConfirmed = true,
            DisplayName = email,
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
