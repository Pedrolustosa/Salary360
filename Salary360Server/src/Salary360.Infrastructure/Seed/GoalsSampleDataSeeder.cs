using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
using Salary360.Infrastructure.Persistence;
using Salary360.Infrastructure.Seed.Interfaces;

namespace Salary360.Infrastructure.Seed;

public sealed class GoalsSampleDataSeeder(
    AppDbContext dbContext,
    IOptions<SeedSettings> seedOptions,
    TimeProvider timeProvider,
    ILogger<GoalsSampleDataSeeder> logger) : ISampleDataSeeder
{
    private const string EmergencyName = "Emergency fund";
    private const string TravelName = "Summer travel";
    private const string PropertyName = "Home down payment";
    private const string CompletedName = "Laptop fund";
    private const string ArchivedName = "Old car fund";
    private const string OverdueName = "Missed gadget";
    private const string EmptyName = "Wedding gift";

    public int GetOrder() => 40;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var settings = seedOptions.Value;
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var current = new DateOnly(now.Year, now.Month, 1);

        await SeedUserAsync(settings.User.Email, fullSet: true, current, now, cancellationToken);
        await SeedUserAsync(settings.Admin.Email, fullSet: false, current, now, cancellationToken);
    }

    private async Task SeedUserAsync(
        string email, bool fullSet, DateOnly current, DateTime now, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email))
            return;

        var user = await dbContext.Users.AsNoTracking()
            .FirstOrDefaultAsync(candidate => candidate.Email == email, cancellationToken);
        if (user is null)
            return;

        if (await dbContext.Goals.AnyAsync(goal => goal.UserId == user.Id, cancellationToken))
        {
            logger.LogInformation("Goal sample data: 0 created, existing goals skipped");
            return;
        }

        var goals = new List<Goal>();
        var emergency = CreateGoal(
            user.Id, EmergencyName, GoalType.EmergencyFund, 10000m, 2000m,
            current.AddMonths(-6), current.AddMonths(6), CategoryColor.Green, CategoryIcon.Banknotes, now);
        AddDeposits(emergency, current, [( -5, 800m), (-4, 900m), (-3, 850m), (-2, 1000m), (-1, 950m)], now);
        goals.Add(emergency);

        var travel = CreateGoal(
            user.Id, TravelName, GoalType.Travel, 6000m, 500m,
            current.AddMonths(-3), current.AddMonths(9), CategoryColor.Teal, CategoryIcon.Sparkles, now);
        AddDeposits(travel, current, [(-3, 400m), (-2, 400m), (-1, 400m)], now);
        goals.Add(travel);

        if (fullSet)
        {
            var property = CreateGoal(
                user.Id, PropertyName, GoalType.Property, 50000m, 1000m,
                current.AddMonths(-8), current.AddMonths(16), CategoryColor.Blue, CategoryIcon.Home, now);
            AddDeposits(property, current, [(-6, 200m), (-4, 150m), (-2, 100m)], now);
            goals.Add(property);

            var completed = CreateGoal(
                user.Id, CompletedName, GoalType.Purchase, 3000m, 500m,
                current.AddMonths(-10), current.AddMonths(2), CategoryColor.Violet, CategoryIcon.CreditCard, now);
            AddDeposits(completed, current, [(-8, 800m), (-6, 900m), (-4, 900m)], now);
            goals.Add(completed);

            var archived = CreateGoal(
                user.Id, ArchivedName, GoalType.Vehicle, 8000m, 1000m,
                current.AddMonths(-12), current.AddMonths(12), CategoryColor.Orange, CategoryIcon.Truck, now);
            AddDeposits(archived, current, [(-10, 500m)], now);
            archived.SetArchived(true, now);
            goals.Add(archived);

            var overdue = CreateGoal(
                user.Id, OverdueName, GoalType.Purchase, 2000m, 100m,
                current.AddMonths(-8), current.AddMonths(-1), CategoryColor.Red, CategoryIcon.ShoppingBag, now);
            AddDeposits(overdue, current, [(-6, 100m), (-4, 50m)], now);
            goals.Add(overdue);

            goals.Add(CreateGoal(
                user.Id, EmptyName, GoalType.Other, 1500m, 0m,
                current, current.AddMonths(12), CategoryColor.Slate, CategoryIcon.EllipsisHorizontal, now));

            var withdrawalMonth = current.AddMonths(-3);
            emergency.AddContribution(
                ContributionKind.Withdrawal, 200m, withdrawalMonth.Year, withdrawalMonth.Month, "Adjustment", now);
        }

        dbContext.Goals.AddRange(goals);
        await dbContext.SaveChangesAsync(cancellationToken);

        await LinkAllocationsAsync(user.Id, emergency.Id, travel.Id, current, cancellationToken);
        logger.LogInformation("Goal sample data: {Created} created", goals.Count);
    }

    private async Task LinkAllocationsAsync(
        Guid userId, Guid emergencyId, Guid travelId, DateOnly current, CancellationToken cancellationToken)
    {
        var allocations = await dbContext.SalaryAllocations
            .Where(allocation => allocation.UserId == userId)
            .OrderByDescending(allocation => allocation.Year)
            .ThenByDescending(allocation => allocation.Month)
            .Take(3)
            .ToListAsync(cancellationToken);

        if (allocations.Count == 0)
            return;

        var now = timeProvider.GetUtcNow().UtcDateTime;
        for (var index = 0; index < allocations.Count; index++)
        {
            var allocation = allocations[index];
            var planned = index switch
            {
                0 => 1200m,
                1 => 950m,
                _ => 700m
            };

            var lines = allocation.Lines
                .OrderBy(line => line.Order)
                .Select(line =>
                {
                    if (line.Type == AllocationLineType.Reserve && line.Name.Contains("Emergency", StringComparison.OrdinalIgnoreCase))
                        return (EmergencyName, line.Type, planned, (Guid?)emergencyId, (Guid?)null);
                    if (line.Type == AllocationLineType.Reserve)
                        return (TravelName, line.Type, 400m, (Guid?)travelId, (Guid?)null);
                    return (line.Name, line.Type, line.Amount, (Guid?)null, line.InvestmentId);
                })
                .ToList();

            if (lines.All(line => line.Item4 is null))
            {
                lines =
                [
                    (EmergencyName, AllocationLineType.Reserve, planned, emergencyId, null),
                    (TravelName, AllocationLineType.Reserve, 400m, travelId, null),
                    ("Investment ETF", AllocationLineType.Investment, 300m, null, null)
                ];
            }

            allocation.Update(allocation.Year, allocation.Month, lines, now);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static Goal CreateGoal(
        Guid userId,
        string name,
        GoalType type,
        decimal target,
        decimal initial,
        DateOnly start,
        DateOnly deadline,
        CategoryColor color,
        CategoryIcon icon,
        DateTime now)
        => new(
            userId, name, type, target, initial,
            start.Year, start.Month, deadline.Year, deadline.Month,
            color, icon, null, now);

    private static void AddDeposits(
        Goal goal, DateOnly current, (int Offset, decimal Amount)[] deposits, DateTime now)
    {
        foreach (var (offset, amount) in deposits)
        {
            var competence = current.AddMonths(offset);
            goal.AddContribution(ContributionKind.Deposit, amount, competence.Year, competence.Month, null, now);
        }
    }
}
