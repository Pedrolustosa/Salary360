using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Interfaces;
using Salary360.Infrastructure.Identity;

namespace Salary360.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options, IDomainEventDispatcher eventDispatcher)
    : IdentityDbContext<ApplicationUser, Microsoft.AspNetCore.Identity.IdentityRole<Guid>, Guid>(options), IUnitOfWork
{
    public DbSet<UserAddress> UserAddresses => Set<UserAddress>();

    public DbSet<SalaryRecord> SalaryRecords => Set<SalaryRecord>();

    public DbSet<SalaryItem> SalaryItems => Set<SalaryItem>();

    public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();

    public DbSet<Expense> Expenses => Set<Expense>();

    public DbSet<SalaryAllocation> SalaryAllocations => Set<SalaryAllocation>();

    public DbSet<AllocationLine> AllocationLines => Set<AllocationLine>();

    public DbSet<Goal> Goals => Set<Goal>();

    public DbSet<GoalContribution> GoalContributions => Set<GoalContribution>();

    public DbSet<Investment> Investments => Set<Investment>();

    public DbSet<InvestmentMovement> InvestmentMovements => Set<InvestmentMovement>();

    public DbSet<InvestmentValuation> InvestmentValuations => Set<InvestmentValuation>();

    public DbSet<FinancingPlan> FinancingPlans => Set<FinancingPlan>();

    public DbSet<FinancingProposal> FinancingProposals => Set<FinancingProposal>();

    public DbSet<FinancingCost> FinancingCosts => Set<FinancingCost>();

    public DbSet<FinancingExtraPayment> FinancingExtraPayments => Set<FinancingExtraPayment>();

    public DbSet<UserAlert> UserAlerts => Set<UserAlert>();

    public DbSet<AlertPreference> AlertPreferences => Set<AlertPreference>();

    public DbSet<FinancialProfile> FinancialProfiles => Set<FinancialProfile>();

    public DbSet<CategoryBudgetGroup> CategoryBudgetGroups => Set<CategoryBudgetGroup>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var aggregates = ChangeTracker.Entries<AggregateRoot>()
            .Select(entry => entry.Entity)
            .Where(aggregate => aggregate.DomainEvents.Count > 0)
            .ToList();

        var domainEvents = aggregates.SelectMany(aggregate => aggregate.DomainEvents).ToList();
        aggregates.ForEach(aggregate => aggregate.ClearDomainEvents());

        var affectedRows = await base.SaveChangesAsync(cancellationToken);

        await eventDispatcher.DispatchAsync(domainEvents, cancellationToken);
        return affectedRows;
    }
}