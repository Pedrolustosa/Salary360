using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Salary360.Application.Financing;
using Salary360.Application.Financing.Interfaces;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
using Salary360.Infrastructure.Persistence;
using Salary360.Infrastructure.Seed.Interfaces;

namespace Salary360.Infrastructure.Seed;

public sealed class FinancingSampleDataSeeder(
    AppDbContext dbContext,
    IOptions<SeedSettings> seedOptions,
    IFinancingSimulator simulator,
    TimeProvider timeProvider,
    AllocationsSampleDataSeeder allocationSampleDataSeeder,
    ILogger<FinancingSampleDataSeeder> logger) : ISampleDataSeeder
{
    private const string PropertyPlan = "Sample property plan";
    private const string VehiclePlan = "Sample vehicle plan";
    private const string OtherPlan = "Sample zero-rate plan";
    private const string ContractedPlan = "Sample contracted home loan";
    private const string StressPlan = "Sample stress limits plan";
    private const string LinkedPlan = "Sample linked down-payment plan";
    private const string AdminPlan = "Admin financing sample";

    public int GetOrder() => 50;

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

        var existingNames = await dbContext.FinancingPlans.AsNoTracking()
            .Where(plan => plan.UserId == user.Id)
            .Select(plan => plan.Name)
            .ToListAsync(cancellationToken);

        var created = 0;

        if (fullSet)
        {
            if (!existingNames.Contains(PropertyPlan))
            {
                var plan = new FinancingPlan(
                    user.Id, PropertyPlan, FinancedAssetType.Property,
                    450000m, 90000m, 360, null, null, now);
                plan.AddProposal("Caixa SAC", AmortizationSystem.Sac, RateKind.Annual, 9.5m, 0.01m, 25m, null, [], now);
                plan.AddProposal("Itaú Price", AmortizationSystem.Price, RateKind.Annual, 10.2m, 0.012m, 30m, null, [], now);
                plan.AddProposal(
                    "Bradesco + costs",
                    AmortizationSystem.Price,
                    RateKind.Annual,
                    11.5m,
                    0.015m,
                    35m,
                    null,
                    [
                        ("ITBI", 9000m, false, true),
                        ("Registry", 3500m, true, true),
                        ("Appraisal", 1200m, true, false)
                    ],
                    now);
                dbContext.FinancingPlans.Add(plan);
                created++;
            }

            if (!existingNames.Contains(VehiclePlan))
            {
                var plan = new FinancingPlan(
                    user.Id, VehiclePlan, FinancedAssetType.Vehicle,
                    80000m, 20000m, 48, null, null, now);
                plan.AddProposal("BV Financeira", AmortizationSystem.Price, RateKind.Monthly, 1.6m, 0.05m, 15m, null, [], now);
                plan.AddProposal("Santander Auto", AmortizationSystem.Sac, RateKind.Monthly, 1.45m, 0.04m, 12m, null, [], now);
                dbContext.FinancingPlans.Add(plan);
                created++;
            }

            if (!existingNames.Contains(OtherPlan))
            {
                var plan = new FinancingPlan(
                    user.Id, OtherPlan, FinancedAssetType.Other,
                    10000m, 0m, 12, null, "Near-zero store credit", now);
                plan.AddProposal("Store 0%", AmortizationSystem.Price, RateKind.Monthly, 0.01m, 0m, 0m, null, [], now);
                dbContext.FinancingPlans.Add(plan);
                created++;
            }

            if (!existingNames.Contains(ContractedPlan))
            {
                var first = SampleHistory.ClampStart(2018, 3, current);
                var plan = new FinancingPlan(
                    user.Id, ContractedPlan, FinancedAssetType.Property,
                    300000m, 60000m, 240, null, null, now);
                var proposal = plan.AddProposal(
                    "Contracted Bank", AmortizationSystem.Price, RateKind.Annual, 9.9m, 0.01m, 20m, null, [], now);
                plan.Contract(proposal.Id, first.Year, first.Month, now);
                plan.AddExtraPayment(first.Year, first.Month, 2000m, ExtraAmortizationEffect.ReduceTerm, now);
                var mid = first.AddMonths(36);
                if (mid <= current)
                    plan.AddExtraPayment(mid.Year, mid.Month, 5000m, ExtraAmortizationEffect.ReduceInstallment, now);
                dbContext.FinancingPlans.Add(plan);
                await dbContext.SaveChangesAsync(cancellationToken);
                await SyncSampleExpensesAsync(user.Id, plan, current, now, cancellationToken);
                created++;
            }

            const string LongVehiclePlan = "Sample long vehicle loan";
            if (!existingNames.Contains(LongVehiclePlan))
            {
                var first = SampleHistory.ClampStart(2015, 6, current);
                var plan = new FinancingPlan(
                    user.Id, LongVehiclePlan, FinancedAssetType.Vehicle,
                    65000m, 15000m, 60, null, null, now);
                var proposal = plan.AddProposal(
                    "Auto Bank Long", AmortizationSystem.Price, RateKind.Monthly, 1.35m, 0.03m, 12m, null, [], now);
                plan.Contract(proposal.Id, first.Year, first.Month, now);
                dbContext.FinancingPlans.Add(plan);
                await dbContext.SaveChangesAsync(cancellationToken);
                await SyncSampleExpensesAsync(user.Id, plan, current, now, cancellationToken);
                created++;
            }

            if (!existingNames.Contains(StressPlan))
            {
                var plan = new FinancingPlan(
                    user.Id, StressPlan, FinancedAssetType.Property,
                    800000m, 160000m, 480, null, null, now);
                var costs = Enumerable.Range(1, FinancingProposal.MaxCosts)
                    .Select(index => ($"Cost {index}", 100m + index, index % 2 == 0, true))
                    .ToList();
                plan.AddProposal(
                    "Stress Bank", AmortizationSystem.Sac, RateKind.Annual, 8.5m, 0.01m, 40m, null, costs, now);
                dbContext.FinancingPlans.Add(plan);
                created++;
            }

            if (!existingNames.Contains(LinkedPlan))
            {
                var goal = await dbContext.Goals.AsNoTracking()
                    .FirstOrDefaultAsync(
                        item => item.UserId == user.Id && item.Name == "Home down payment",
                        cancellationToken);
                var plan = new FinancingPlan(
                    user.Id, LinkedPlan, FinancedAssetType.Property,
                    500000m, 50000m, 300, goal?.Id, null, now);
                plan.AddProposal("Linked Bank", AmortizationSystem.Price, RateKind.Annual, 10m, 0.01m, 25m, null, [], now);
                dbContext.FinancingPlans.Add(plan);
                created++;
            }
        }
        else if (!existingNames.Contains(AdminPlan))
        {
            var plan = new FinancingPlan(
                user.Id, AdminPlan, FinancedAssetType.Vehicle,
                40000m, 8000m, 36, null, null, now);
            plan.AddProposal("Admin Bank", AmortizationSystem.Price, RateKind.Monthly, 1.2m, 0.02m, 10m, null, [], now);
            dbContext.FinancingPlans.Add(plan);
            created++;
        }

        if (created > 0)
            await dbContext.SaveChangesAsync(cancellationToken);

        await EnsureDashboardFinancingAsync(user.Id, fullSet, current, now, cancellationToken);

        var allocationUpdated = await allocationSampleDataSeeder.EnsureDashboardAllocationScenarioAsync(
            user.Id, current, isAdmin: !fullSet, cancellationToken);
        if (allocationUpdated > 0)
            await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Financing sample data: {Created} created for {Email}", created, email);
    }

    private async Task EnsureDashboardFinancingAsync(
        Guid userId,
        bool fullSet,
        DateOnly current,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var planName = fullSet ? ContractedPlan : AdminPlan;
        var plan = await dbContext.FinancingPlans
            .Include(item => item.Proposals)
            .Include(item => item.ExtraPayments)
            .FirstOrDefaultAsync(item => item.UserId == userId && item.Name == planName, cancellationToken);

        if (plan is null || plan.Status != FinancingPlanStatus.Contracted)
            return;

        if (!fullSet)
            return;

        var proposal = plan.GetContractedProposal();
        var extras = FinancingProposalSimulation.ToExtraInputs(plan.ExtraPayments);
        var summary = FinancingProposalSimulation.Simulate(
            simulator,
            plan,
            proposal,
            extras,
            plan.FirstInstallmentYear,
            plan.FirstInstallmentMonth);

        var row = summary.Schedule.Schedule
            .FirstOrDefault(item => item.Year == current.Year && item.Month == current.Month);
        if (row is null || row.Year is null || row.Month is null)
            return;

        var expenseName = $"{plan.Name} #{row.Number}";
        var exists = await dbContext.Expenses.AnyAsync(
            expense => expense.UserId == userId
                       && expense.FinancingPlanId == plan.Id
                       && expense.Year == current.Year
                       && expense.Month == current.Month,
            cancellationToken);
        if (exists)
            return;

        var debts = await dbContext.ExpenseCategories
            .FirstOrDefaultAsync(category => category.UserId == userId && category.SystemKey == "debts", cancellationToken);
        if (debts is null)
            return;

        dbContext.Expenses.Add(new Expense(
            userId,
            debts.Id,
            expenseName,
            ExpenseType.Fixed,
            row.TotalInstallment,
            current.Year,
            current.Month,
            null,
            false,
            null,
            null,
            now,
            null,
            plan.Id,
            row.Number));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task SyncSampleExpensesAsync(
        Guid userId,
        FinancingPlan plan,
        DateOnly current,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var debts = await dbContext.ExpenseCategories
            .FirstOrDefaultAsync(category => category.UserId == userId && category.SystemKey == "debts", cancellationToken);
        if (debts is null)
            return;

        var proposal = plan.GetContractedProposal();
        var extras = FinancingProposalSimulation.ToExtraInputs(plan.ExtraPayments);
        var summary = FinancingProposalSimulation.Simulate(
            simulator,
            plan,
            proposal,
            extras,
            plan.FirstInstallmentYear,
            plan.FirstInstallmentMonth);

        var limit = current.AddMonths(Expense.MaxFutureMonths);
        foreach (var row in summary.Schedule.Schedule)
        {
            if (row.Year is null || row.Month is null)
                continue;

            var competence = new DateOnly(row.Year.Value, row.Month.Value, 1);
            if (competence > limit)
                continue;

            var isPast = competence < current;
            dbContext.Expenses.Add(new Expense(
                userId,
                debts.Id,
                $"{plan.Name} #{row.Number}",
                ExpenseType.Fixed,
                row.TotalInstallment,
                row.Year.Value,
                row.Month.Value,
                null,
                isPast,
                null,
                null,
                now,
                isPast ? now : null,
                plan.Id,
                row.Number));
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
