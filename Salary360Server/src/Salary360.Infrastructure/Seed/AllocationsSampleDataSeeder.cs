using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
using Salary360.Infrastructure.Persistence;
using Salary360.Infrastructure.Seed.Interfaces;

namespace Salary360.Infrastructure.Seed;

public sealed class AllocationsSampleDataSeeder(
    AppDbContext dbContext,
    IOptions<SeedSettings> seedOptions,
    TimeProvider timeProvider,
    ILogger<AllocationsSampleDataSeeder> logger) : ISampleDataSeeder
{
    public int GetOrder() => 30;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var settings = seedOptions.Value;
        var utcNow = timeProvider.GetUtcNow();
        var current = new DateOnly(utcNow.Year, utcNow.Month, 1);

        await SeedForEmailAsync(settings.User.Email, current, months: 3, cancellationToken);
        await SeedForEmailAsync(settings.Admin.Email, current, months: 1, cancellationToken);
    }

    private async Task SeedForEmailAsync(
        string email, DateOnly current, int months, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email))
            return;

        var user = await dbContext.Users.AsNoTracking()
            .FirstOrDefaultAsync(candidate => candidate.Email == email, cancellationToken);
        if (user is null)
            return;

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var created = 0;
        for (var offset = 0; offset < months; offset++)
        {
            var competence = current.AddMonths(-offset);
            var exists = await dbContext.SalaryAllocations.AnyAsync(
                allocation => allocation.UserId == user.Id
                              && allocation.Year == competence.Year
                              && allocation.Month == competence.Month,
                cancellationToken);
            if (exists)
                continue;

            var lines = new List<(string, AllocationLineType, decimal, Guid?, Guid?)>
            {
                ("Emergency reserve", AllocationLineType.Reserve, 500m + offset * 50m, null, null),
                ("Investment ETF", AllocationLineType.Investment, 300m, null, null)
            };

            dbContext.SalaryAllocations.Add(new SalaryAllocation(user.Id, competence.Year, competence.Month, lines, now));
            created++;
        }

        if (created > 0)
            await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Allocation sample data: {Created} created for seed user", created);
    }
}
