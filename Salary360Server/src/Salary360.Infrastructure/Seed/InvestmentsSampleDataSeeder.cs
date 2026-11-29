using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;
using Salary360.Infrastructure.Persistence;
using Salary360.Infrastructure.Seed.Interfaces;

namespace Salary360.Infrastructure.Seed;

public sealed class InvestmentsSampleDataSeeder(
    AppDbContext dbContext,
    IOptions<SeedSettings> seedOptions,
    TimeProvider timeProvider,
    ILogger<InvestmentsSampleDataSeeder> logger) : ISampleDataSeeder
{
    private const string FixedIncomeName = "CDB Banco Alpha";
    private const string TreasuryName = "Tesouro Selic";
    private const string StocksName = "Equity basket";
    private const string ReitName = "REIT Fund XI";
    private const string PensionName = "Private pension";
    private const string CryptoName = "Bitcoin spot";
    private const string AdminName = "Admin treasury sample";

    public int GetOrder() => 45;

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

        if (await dbContext.Investments.AnyAsync(investment => investment.UserId == user.Id, cancellationToken))
        {
            logger.LogInformation("Investment sample data: 0 created, existing investments skipped");
            return;
        }

        var investments = fullSet
            ? BuildFullSet(user.Id, current, now)
            : BuildAdminSet(user.Id, current, now);

        dbContext.Investments.AddRange(investments);
        await dbContext.SaveChangesAsync(cancellationToken);

        if (fullSet)
        {
            var fixedIncome = investments.First(item => item.Name == FixedIncomeName);
            var treasury = investments.First(item => item.Name == TreasuryName);
            var stocks = investments.First(item => item.Name == StocksName);
            await LinkAllocationsAsync(user.Id, fixedIncome, treasury, stocks, current, now, cancellationToken);
        }

        logger.LogInformation("Investment sample data: {Created} created", investments.Count);
    }

    private static List<Investment> BuildFullSet(Guid userId, DateOnly current, DateTime now)
    {
        var fixedIncome = CreateInvestment(
            userId, FixedIncomeName, InvestmentType.FixedIncome, "Banco Alpha",
            CategoryColor.Green, CategoryIcon.Banknotes, now);
        AddMonthlyContributions(fixedIncome, current, months: 36, amount: 800m, now);
        AddValuations(fixedIncome, current, months: 36, swing: 0.012m, now);

        var treasury = CreateInvestment(
            userId, TreasuryName, InvestmentType.Treasury, "Tesouro Direto",
            CategoryColor.Blue, CategoryIcon.ReceiptPercent, now);
        AddMonthlyContributions(treasury, current, months: 30, amount: 200m, now);
        AddValuations(treasury, current, months: 30, swing: 0.004m, now);

        var stocks = CreateInvestment(
            userId, StocksName, InvestmentType.Stocks, "Clear Corretora",
            CategoryColor.Violet, CategoryIcon.Sparkles, now);
        AddMonthlyContributions(stocks, current, months: 24, amount: 150m, now);
        AddValuations(stocks, current, months: 24, swing: 0.035m, now);
        var withdrawalMonth = current.AddMonths(-6);
        stocks.AddMovement(
            MovementKind.Withdrawal, 200m, withdrawalMonth.Year, withdrawalMonth.Month, "Rebalance", now);

        var reit = CreateInvestment(
            userId, ReitName, InvestmentType.RealEstateFunds, "XP Investimentos",
            CategoryColor.Teal, CategoryIcon.Home, now);
        AddMonthlyContributions(reit, current, months: 24, amount: 100m, now);
        AddValuations(reit, current, months: 24, swing: 0.02m, now);

        var pension = CreateInvestment(
            userId, PensionName, InvestmentType.Pension, "Brasilprev",
            CategoryColor.Amber, CategoryIcon.Heart, now);
        AddMonthlyContributions(pension, current, months: 24, amount: 120m, now);

        var crypto = CreateInvestment(
            userId, CryptoName, InvestmentType.Crypto, "Mercado Bitcoin",
            CategoryColor.Orange, CategoryIcon.CreditCard, now);
        AddMonthlyContributions(crypto, current, months: 18, amount: 50m, now);
        AddValuations(crypto, current, months: 18, swing: 0.08m, now);
        crypto.SetArchived(true, now);

        return [fixedIncome, treasury, stocks, reit, pension, crypto];
    }

    private static List<Investment> BuildAdminSet(Guid userId, DateOnly current, DateTime now)
    {
        var treasury = CreateInvestment(
            userId, AdminName, InvestmentType.Treasury, "Tesouro Direto",
            CategoryColor.Blue, CategoryIcon.ReceiptPercent, now);
        AddMonthlyContributions(treasury, current, months: 6, amount: 300m, now);
        AddValuations(treasury, current, months: 6, swing: 0.003m, now);
        return [treasury];
    }

    private async Task LinkAllocationsAsync(
        Guid userId,
        Investment fixedIncome,
        Investment treasury,
        Investment stocks,
        DateOnly current,
        DateTime now,
        CancellationToken cancellationToken)
    {
        dbContext.ChangeTracker.Clear();

        var existing = await dbContext.SalaryAllocations
            .Include(item => item.Lines)
            .Where(item => item.UserId == userId && item.Year == current.Year && item.Month == current.Month)
            .ToListAsync(cancellationToken);

        var reserve = existing
            .SelectMany(item => item.Lines)
            .Where(line => line.Type == AllocationLineType.Reserve)
            .OrderBy(line => line.Order)
            .Select(line => (line.Name, line.Type, line.Amount, line.GoalId, (Guid?)null))
            .FirstOrDefault();

        if (existing.Count > 0)
            dbContext.SalaryAllocations.RemoveRange(existing);

        var fixedContributed = ContributionInMonth(fixedIncome, current);
        var treasuryContributed = ContributionInMonth(treasury, current);
        var stocksContributed = ContributionInMonth(stocks, current);

        var lines = new List<(string Name, AllocationLineType Type, decimal Amount, Guid? GoalId, Guid? InvestmentId)>();
        if (reserve.Name is not null)
            lines.Add(reserve);
        else
            lines.Add(("Emergency reserve", AllocationLineType.Reserve, 500m, null, null));

        lines.Add((FixedIncomeName, AllocationLineType.Investment, fixedContributed + 200m, null, fixedIncome.Id));
        lines.Add((TreasuryName, AllocationLineType.Investment, Math.Max(50m, treasuryContributed - 50m), null, treasury.Id));
        lines.Add((StocksName, AllocationLineType.Investment, stocksContributed, null, stocks.Id));

        dbContext.SalaryAllocations.Add(new SalaryAllocation(userId, current.Year, current.Month, lines, now));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static decimal ContributionInMonth(Investment investment, DateOnly current)
        => investment.Movements
            .Where(movement =>
                movement.Kind == MovementKind.Contribution
                && movement.Year == current.Year
                && movement.Month == current.Month)
            .Sum(movement => movement.Amount);

    private static Investment CreateInvestment(
        Guid userId,
        string name,
        InvestmentType type,
        string institution,
        CategoryColor color,
        CategoryIcon icon,
        DateTime now)
        => new(userId, name, type, institution, color, icon, null, now);

    private static void AddMonthlyContributions(
        Investment investment, DateOnly current, int months, decimal amount, DateTime now)
    {
        for (var offset = months - 1; offset >= 0; offset--)
        {
            var competence = current.AddMonths(-offset);
            investment.AddMovement(
                MovementKind.Contribution, amount, competence.Year, competence.Month, null, now);
        }
    }

    private static void AddValuations(
        Investment investment,
        DateOnly current,
        int months,
        decimal swing,
        DateTime now)
    {
        var running = 0m;
        for (var offset = months - 1; offset >= 0; offset--)
        {
            var competence = current.AddMonths(-offset);
            var contributed = investment.Movements
                .Where(movement =>
                    movement.Kind == MovementKind.Contribution
                    && movement.Year == competence.Year
                    && movement.Month == competence.Month)
                .Sum(movement => movement.Amount);
            running += contributed;

            var wave = (decimal)Math.Sin(offset * 0.7) * swing;
            var marketValue = Math.Max(0m, running * (1m + wave));
            investment.SetValuation(competence.Year, competence.Month, marketValue, now);
        }
    }
}
