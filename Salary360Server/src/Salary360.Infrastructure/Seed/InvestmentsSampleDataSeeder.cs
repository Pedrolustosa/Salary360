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
            await EnsureDashboardInvestmentsAsync(user.Id, fullSet, current, now, cancellationToken);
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
        await EnsureDashboardInvestmentsAsync(user.Id, fullSet, current, now, cancellationToken);
    }

    private async Task EnsureDashboardInvestmentsAsync(
        Guid userId,
        bool fullSet,
        DateOnly current,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var investments = await dbContext.Investments
            .Include(item => item.Movements)
            .Where(item => item.UserId == userId && !item.IsArchived)
            .ToListAsync(cancellationToken);

        if (investments.Count == 0)
            return;

        var changed = false;
        foreach (var investment in investments)
        {
            if (!fullSet && investment.Name != ReitName)
                continue;
            if (fullSet && investment.Name == ReitName)
                continue;

            var movementIds = investment.Movements
                .Where(movement =>
                    movement.Kind == MovementKind.Contribution
                    && movement.Year == current.Year
                    && movement.Month == current.Month)
                .Select(movement => movement.Id)
                .ToList();

            foreach (var movementId in movementIds)
            {
                investment.RemoveMovement(movementId, now);
                changed = true;
            }
        }

        if (changed)
            await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static List<Investment> BuildFullSet(Guid userId, DateOnly current, DateTime now)
    {
        var fixedIncome = CreateInvestment(
            userId, FixedIncomeName, InvestmentType.FixedIncome, "Banco Alpha",
            CategoryColor.Green, CategoryIcon.Banknotes, now);
        SeedSeries(
            fixedIncome,
            SampleHistory.ClampStart(2010, 1, current),
            current,
            baseAmount: 1200m,
            annualStep: 120m,
            swing: 0.012m,
            now,
            Withdrawal(2014, 6, 1500m, "Liquidity"),
            Withdrawal(2018, 3, 2000m, "Home renovation"),
            Withdrawal(2022, 9, 2500m, "Tax payment"));

        var treasury = CreateInvestment(
            userId, TreasuryName, InvestmentType.Treasury, "Tesouro Direto",
            CategoryColor.Blue, CategoryIcon.ReceiptPercent, now);
        SeedSeries(
            treasury,
            SampleHistory.ClampStart(2012, 3, current),
            current,
            baseAmount: 150m,
            annualStep: 15m,
            swing: 0.004m,
            now,
            Withdrawal(2019, 11, 800m, "Emergency"));

        var stocks = CreateInvestment(
            userId, StocksName, InvestmentType.Stocks, "Clear Corretora",
            CategoryColor.Violet, CategoryIcon.Sparkles, now);
        SeedSeries(
            stocks,
            SampleHistory.ClampStart(2015, 1, current),
            current,
            baseAmount: 120m,
            annualStep: 20m,
            swing: 0.04m,
            now,
            Withdrawal(2018, 2, 400m, "Rebalance"),
            Withdrawal(2020, 4, 600m, "Crash trim"),
            Withdrawal(2024, 5, 200m, "Rebalance"));

        var reit = CreateInvestment(
            userId, ReitName, InvestmentType.RealEstateFunds, "XP Investimentos",
            CategoryColor.Teal, CategoryIcon.Home, now);
        var reitEnd = current.AddMonths(-1);
        if (reitEnd < SampleHistory.ClampStart(2016, 6, current))
            reitEnd = SampleHistory.ClampStart(2016, 6, current);
        SeedSeries(
            reit,
            SampleHistory.ClampStart(2016, 6, current),
            reitEnd,
            baseAmount: 80m,
            annualStep: 10m,
            swing: 0.02m,
            now,
            Withdrawal(2021, 8, 500m, "Portfolio rebalance"));

        var pension = CreateInvestment(
            userId, PensionName, InvestmentType.Pension, "Brasilprev",
            CategoryColor.Amber, CategoryIcon.Heart, now);
        SeedSeries(
            pension,
            SampleHistory.ClampStart(2011, 1, current),
            current,
            baseAmount: 100m,
            annualStep: 12m,
            swing: null,
            now);

        var crypto = CreateInvestment(
            userId, CryptoName, InvestmentType.Crypto, "Mercado Bitcoin",
            CategoryColor.Orange, CategoryIcon.CreditCard, now);
        SeedSeries(
            crypto,
            SampleHistory.ClampStart(2018, 1, current),
            current,
            baseAmount: 40m,
            annualStep: 5m,
            swing: 0.09m,
            now,
            Withdrawal(2021, 11, 300m, "Take profit"),
            Withdrawal(2025, 1, 150m, "Partial exit"));
        crypto.SetArchived(true, now);

        return [fixedIncome, treasury, stocks, reit, pension, crypto];
    }

    private static List<Investment> BuildAdminSet(Guid userId, DateOnly current, DateTime now)
    {
        var treasury = CreateInvestment(
            userId, AdminName, InvestmentType.Treasury, "Tesouro Direto",
            CategoryColor.Blue, CategoryIcon.ReceiptPercent, now);
        SeedSeries(
            treasury,
            SampleHistory.ClampStart(2018, 1, current),
            current,
            baseAmount: 250m,
            annualStep: 20m,
            swing: 0.003m,
            now);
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

    private static (int Year, int Month, decimal Amount, string? Note) Withdrawal(
        int year, int month, decimal amount, string? note)
        => (year, month, amount, note);

    private static void SeedSeries(
        Investment investment,
        DateOnly start,
        DateOnly current,
        decimal baseAmount,
        decimal annualStep,
        decimal? swing,
        DateTime now,
        params (int Year, int Month, decimal Amount, string? Note)[] withdrawals)
    {
        if (start > current)
            return;

        var netInvested = 0m;
        var months = SampleHistory.MonthsInclusive(start, current);
        for (var index = 0; index < months; index++)
        {
            var competence = start.AddMonths(index);
            var yearsElapsed = competence.Year - start.Year;
            var amount = baseAmount + annualStep * yearsElapsed;
            investment.AddMovement(
                MovementKind.Contribution, amount, competence.Year, competence.Month, null, now);
            netInvested += amount;

            if (swing is not null)
            {
                var wave = (decimal)Math.Sin(index * 0.55) * swing.Value;
                var trend = Math.Min(0.35m, yearsElapsed * 0.018m);
                var marketValue = Math.Clamp(netInvested * (1m + wave + trend), 0m, InvestmentValuation.MaxAmount);
                investment.SetValuation(competence.Year, competence.Month, marketValue, now);
            }

            foreach (var withdrawal in withdrawals.Where(item =>
                         item.Year == competence.Year && item.Month == competence.Month))
            {
                investment.AddMovement(
                    MovementKind.Withdrawal,
                    withdrawal.Amount,
                    competence.Year,
                    competence.Month,
                    withdrawal.Note,
                    now);
                netInvested = Math.Max(0m, netInvested - withdrawal.Amount);
            }
        }
    }

}
