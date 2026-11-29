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
        var volume = SampleDataVolumeCounts.Parse(settings.SampleData.Volume);
        var utcNow = timeProvider.GetUtcNow();
        var current = new DateOnly(utcNow.Year, utcNow.Month, 1);

        await SeedForEmailAsync(
            settings.User.Email,
            current,
            SampleDataVolumeCounts.UserAllocationMonthCount(volume, current),
            cancellationToken);
        await SeedForEmailAsync(
            settings.Admin.Email,
            current,
            SampleDataVolumeCounts.AdminAllocationMonthCount(volume, current),
            cancellationToken);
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

        var salaryMonths = await dbContext.SalaryRecords.AsNoTracking()
            .Where(record => record.UserId == user.Id)
            .OrderByDescending(record => record.Year)
            .ThenByDescending(record => record.Month)
            .Select(record => new { record.Year, record.Month })
            .Take(months)
            .ToListAsync(cancellationToken);

        var competences = salaryMonths.Count > 0
            ? salaryMonths.Select(item => new DateOnly(item.Year, item.Month, 1)).ToList()
            : SampleHistory.Competences(current.AddMonths(-(months - 1)), current).Reverse().Take(months).ToList();

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var created = 0;
        foreach (var competence in competences)
        {
            var exists = await dbContext.SalaryAllocations.AnyAsync(
                allocation => allocation.UserId == user.Id
                              && allocation.Year == competence.Year
                              && allocation.Month == competence.Month,
                cancellationToken);
            if (exists)
                continue;

            var years = competence.Year - SampleHistory.Anchor.Year;
            var reserve = 400m + years * 25m + (competence.Month % 4) * 20m;
            var investment = 250m + years * 20m + (competence.Month % 3) * 15m;

            var lines = new List<(string, AllocationLineType, decimal, Guid?, Guid?)>
            {
                ("Emergency reserve", AllocationLineType.Reserve, reserve, null, null),
                ("Investment ETF", AllocationLineType.Investment, investment, null, null)
            };

            if (competence.Month is 6 or 12)
                lines.Add(("Vacation reserve", AllocationLineType.Reserve, 150m + years * 10m, null, null));

            dbContext.SalaryAllocations.Add(new SalaryAllocation(user.Id, competence.Year, competence.Month, lines, now));
            created++;
        }

        if (created > 0)
            await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Allocation sample data: {Created} created for seed user", created);
    }
}
