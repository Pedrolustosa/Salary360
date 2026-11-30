using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Salary360.Domain.Common;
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
    private const string DashboardBehindName = "Dashboard pace behind";
    private const string DashboardAheadName = "Dashboard pace ahead";
    private const string DashboardPendingName = "Dashboard pending reserve";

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

        var hasGoals = await dbContext.Goals.AnyAsync(goal => goal.UserId == user.Id, cancellationToken);
        if (hasGoals)
        {
            logger.LogInformation("Goal sample data: 0 created, existing goals skipped");
            await EnsureDashboardGoalsAsync(user.Id, fullSet, current, now, cancellationToken);
            return;
        }

        var goals = new List<Goal>();
        var emergencyStart = SampleHistory.ClampStart(2010, 6, current);
        var emergency = CreateGoal(
            user.Id, EmergencyName, GoalType.EmergencyFund, 25000m, 500m,
            emergencyStart, current.AddMonths(18), CategoryColor.Green, CategoryIcon.Banknotes, now);
        AddMonthlyDeposits(emergency, emergencyStart, current, 200m, 15m, now, skipEvery: 7);
        emergency.AddContribution(
            ContributionKind.Withdrawal, 400m, current.AddMonths(-4).Year, current.AddMonths(-4).Month, "Adjustment", now);
        goals.Add(emergency);

        var travelStart = SampleHistory.ClampStart(2022, 1, current);
        var travel = CreateGoal(
            user.Id, TravelName, GoalType.Travel, 8000m, 300m,
            travelStart, current.AddMonths(10), CategoryColor.Teal, CategoryIcon.Sparkles, now);
        AddMonthlyDeposits(travel, travelStart, current, 180m, 10m, now, skipEvery: 5);
        goals.Add(travel);

        if (fullSet)
        {
            var propertyStart = SampleHistory.ClampStart(2012, 3, current);
            var property = CreateGoal(
                user.Id, PropertyName, GoalType.Property, 120000m, 2000m,
                propertyStart, current.AddMonths(36), CategoryColor.Blue, CategoryIcon.Home, now);
            AddMonthlyDeposits(property, propertyStart, current, 350m, 25m, now, skipEvery: 11);
            goals.Add(property);

            var completedStart = SampleHistory.ClampStart(2019, 1, current);
            var completed = CreateGoal(
                user.Id, CompletedName, GoalType.Purchase, 4500m, 400m,
                completedStart, current.AddMonths(2), CategoryColor.Violet, CategoryIcon.CreditCard, now);
            AddMonthlyDeposits(completed, completedStart, current.AddMonths(-2), 250m, 10m, now, skipEvery: 0);
            goals.Add(completed);

            var archivedStart = SampleHistory.ClampStart(2016, 1, current);
            var archived = CreateGoal(
                user.Id, ArchivedName, GoalType.Vehicle, 12000m, 800m,
                archivedStart, current.AddMonths(12), CategoryColor.Orange, CategoryIcon.Truck, now);
            AddMonthlyDeposits(archived, archivedStart, current.AddMonths(-24), 220m, 10m, now, skipEvery: 4);
            archived.SetArchived(true, now);
            goals.Add(archived);

            var overdueStart = SampleHistory.ClampStart(2023, 1, current);
            var overdue = CreateGoal(
                user.Id, OverdueName, GoalType.Purchase, 2500m, 100m,
                overdueStart, current.AddMonths(-1), CategoryColor.Red, CategoryIcon.ShoppingBag, now);
            AddMonthlyDeposits(overdue, overdueStart, current.AddMonths(-2), 80m, 5m, now, skipEvery: 3);
            goals.Add(overdue);

            goals.Add(CreateGoal(
                user.Id, EmptyName, GoalType.Other, 1500m, 0m,
                current, current.AddMonths(12), CategoryColor.Slate, CategoryIcon.EllipsisHorizontal, now));
        }

        dbContext.Goals.AddRange(goals);
        await dbContext.SaveChangesAsync(cancellationToken);

        await LinkAllocationsAsync(user.Id, emergency.Id, travel.Id, current, cancellationToken);
        logger.LogInformation("Goal sample data: {Created} created", goals.Count);
        await EnsureDashboardGoalsAsync(user.Id, fullSet, current, now, cancellationToken);
    }

    private async Task LinkAllocationsAsync(
        Guid userId, Guid emergencyId, Guid travelId, DateOnly current, CancellationToken cancellationToken)
    {
        var allocations = await dbContext.SalaryAllocations
            .Where(allocation => allocation.UserId == userId)
            .OrderByDescending(allocation => allocation.Year)
            .ThenByDescending(allocation => allocation.Month)
            .Take(12)
            .ToListAsync(cancellationToken);

        if (allocations.Count == 0)
            return;

        var now = timeProvider.GetUtcNow().UtcDateTime;
        for (var index = 0; index < allocations.Count; index++)
        {
            var allocation = allocations[index];
            var planned = 900m + index * 20m;

            var lines = allocation.Lines
                .OrderBy(line => line.Order)
                .Select(line =>
                {
                    if (line.Type == AllocationLineType.Reserve && line.Name.Contains("Emergency", StringComparison.OrdinalIgnoreCase))
                        return (EmergencyName, line.Type, planned, (Guid?)emergencyId, line.InvestmentId);
                    if (line.Type == AllocationLineType.Reserve && line.Name.Contains("Vacation", StringComparison.OrdinalIgnoreCase))
                        return (TravelName, line.Type, 300m, (Guid?)travelId, line.InvestmentId);
                    if (line.Type == AllocationLineType.Reserve)
                        return (TravelName, line.Type, 350m, (Guid?)travelId, line.InvestmentId);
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

    private async Task EnsureDashboardGoalsAsync(
        Guid userId,
        bool fullSet,
        DateOnly current,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var existingNames = await dbContext.Goals.AsNoTracking()
            .Where(goal => goal.UserId == userId)
            .Select(goal => goal.Name)
            .ToListAsync(cancellationToken);

        var created = 0;
        Guid? pendingId = null;

        if (fullSet && !existingNames.Contains(DashboardBehindName))
        {
            var start = current.AddMonths(-12);
            var deadline = current.AddMonths(12);
            var behind = CreateGoal(
                userId, DashboardBehindName, GoalType.Other, 12_000m, 0m,
                start, deadline, CategoryColor.Red, CategoryIcon.ShoppingBag, now);
            AddMonthlyDeposits(behind, start, current.AddMonths(-9), 120m, 0m, now, skipEvery: 0);
            dbContext.Goals.Add(behind);
            created++;
        }

        if (fullSet && !existingNames.Contains(DashboardAheadName))
        {
            var start = current.AddMonths(-12);
            var deadline = current.AddMonths(12);
            var ahead = CreateGoal(
                userId, DashboardAheadName, GoalType.Other, 12_000m, 1_000m,
                start, deadline, CategoryColor.Green, CategoryIcon.Banknotes, now);
            AddMonthlyDeposits(ahead, start, current, 520m, 0m, now, skipEvery: 0);
            dbContext.Goals.Add(ahead);
            created++;
        }

        if (!existingNames.Contains(DashboardPendingName))
        {
            var start = current;
            var deadline = current.AddMonths(18);
            var initial = fullSet ? 0m : 200m;
            var pending = CreateGoal(
                userId, DashboardPendingName, GoalType.Other, 3_000m, initial,
                start, deadline, CategoryColor.Amber, CategoryIcon.EllipsisHorizontal, now);
            dbContext.Goals.Add(pending);
            pendingId = pending.Id;
            created++;
        }
        else
        {
            pendingId = await dbContext.Goals.AsNoTracking()
                .Where(goal => goal.UserId == userId && goal.Name == DashboardPendingName)
                .Select(goal => goal.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        if (created > 0)
            await dbContext.SaveChangesAsync(cancellationToken);

        if (pendingId is not null && pendingId != Guid.Empty)
            await EnsurePendingGoalAllocationAsync(userId, pendingId.Value, fullSet, current, now, cancellationToken);

        if (created > 0)
            logger.LogInformation("Goal dashboard sample data: {Created} created", created);
    }

    private async Task EnsurePendingGoalAllocationAsync(
        Guid userId,
        Guid pendingGoalId,
        bool fullSet,
        DateOnly current,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var allocation = await dbContext.SalaryAllocations
            .Include(item => item.Lines)
            .FirstOrDefaultAsync(
                item => item.UserId == userId && item.Year == current.Year && item.Month == current.Month,
                cancellationToken);

        if (allocation is null)
            return;

        if (allocation.Lines.Any(line => line.GoalId == pendingGoalId))
            return;

        var planned = fullSet ? Money.Round(320m) : Money.Round(150m);
        var lines = allocation.Lines
            .OrderBy(line => line.Order)
            .Select(line => (line.Name, line.Type, line.Amount, line.GoalId, line.InvestmentId))
            .ToList();
        lines.Add((DashboardPendingName, AllocationLineType.Reserve, planned, pendingGoalId, null));
        allocation.Update(allocation.Year, allocation.Month, lines, now);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static void AddMonthlyDeposits(
        Goal goal,
        DateOnly start,
        DateOnly end,
        decimal baseAmount,
        decimal annualStep,
        DateTime now,
        int skipEvery)
    {
        if (end < start)
            return;

        var index = 0;
        foreach (var competence in SampleHistory.Competences(start, end))
        {
            if (skipEvery > 0 && index > 0 && index % skipEvery == 0)
            {
                index++;
                continue;
            }

            if (goal.Contributions.Count >= Goal.MaxContributions)
                break;

            var years = competence.Year - start.Year;
            var amount = baseAmount + annualStep * years;
            goal.AddContribution(
                ContributionKind.Deposit, amount, competence.Year, competence.Month, null, now);
            index++;
        }
    }
}
