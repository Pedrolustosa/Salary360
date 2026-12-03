using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
using Salary360.Infrastructure.Persistence;
using Salary360.Infrastructure.Seed.Interfaces;

namespace Salary360.Infrastructure.Seed;

public sealed class FinancialProfileSampleDataSeeder(
    AppDbContext dbContext,
    IOptions<SeedSettings> seedOptions,
    TimeProvider timeProvider,
    ILogger<FinancialProfileSampleDataSeeder> logger) : ISampleDataSeeder
{
    private static readonly Dictionary<string, BudgetGroup> Groups = new(StringComparer.Ordinal)
    {
        ["housing"] = BudgetGroup.Needs,
        ["food"] = BudgetGroup.Needs,
        ["transport"] = BudgetGroup.Needs,
        ["health"] = BudgetGroup.Needs,
        ["education"] = BudgetGroup.Needs,
        ["leisure"] = BudgetGroup.Wants,
        ["subscriptions"] = BudgetGroup.Wants
    };

    public int GetOrder() => 70;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var settings = seedOptions.Value;
        var createdProfiles = 0;
        var createdGroups = 0;
        (createdProfiles, createdGroups) = await SeedUserAsync(settings.User.Email, createProfile: true, cancellationToken);
        await SeedUserAsync(settings.Admin.Email, createProfile: false, cancellationToken);
        logger.LogInformation(
            "Financial profile sample data created {Profiles} profiles and {Groups} groups.",
            createdProfiles,
            createdGroups);
    }

    private async Task<(int Profiles, int Groups)> SeedUserAsync(
        string email,
        bool createProfile,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email) || !createProfile)
            return (0, 0);

        var user = await dbContext.Users.AsNoTracking()
            .FirstOrDefaultAsync(candidate => candidate.Email == email, cancellationToken);
        if (user is null)
            return (0, 0);

        var exists = await dbContext.FinancialProfiles.AsNoTracking()
            .AnyAsync(profile => profile.UserId == user.Id, cancellationToken);
        if (exists)
            return (0, 0);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        dbContext.FinancialProfiles.Add(FinancialProfile.Create(
            user.Id,
            FinancialProfile.DefaultEmergencyReserveMonths,
            FinancialProfile.DefaultSavingsRatePercent,
            AllocationModel.FiftyThirtyTwenty,
            0m,
            0m,
            0m,
            FinancialProfile.DefaultPayday,
            FinancialProfile.DefaultHorizonMonths,
            null,
            false,
            FinancialProfile.DefaultDashboardMonthWindow,
            null,
            null,
            now));

        var categories = await dbContext.ExpenseCategories.AsNoTracking()
            .Where(category => category.UserId == user.Id && category.SystemKey != null)
            .ToListAsync(cancellationToken);
        var groups = categories
            .Where(category => category.SystemKey is not null && Groups.ContainsKey(category.SystemKey))
            .Select(category => new CategoryBudgetGroup(user.Id, category.Id, Groups[category.SystemKey!]))
            .ToList();
        dbContext.CategoryBudgetGroups.AddRange(groups);
        await dbContext.SaveChangesAsync(cancellationToken);
        return (1, groups.Count);
    }
}
