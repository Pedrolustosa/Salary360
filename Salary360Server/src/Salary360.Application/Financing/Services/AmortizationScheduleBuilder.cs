using Salary360.Application.Financing.Dtos;
using Salary360.Application.Financing.Interfaces;
using Salary360.Domain.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Services;

public sealed class AmortizationScheduleBuilder(IAmortizationStrategyFactory strategyFactory) : IAmortizationScheduleBuilder
{
    public AmortizationScheduleResultDto Build(AmortizationScheduleRequestDto request)
    {
        if (request.Principal <= 0m)
            throw new DomainException("Principal must be positive.", "must_be_positive");

        if (request.TermMonths < 1)
            throw new DomainException("Term is invalid.", "invalid_term");

        var extras = request.Extras ?? [];
        if (extras.Count > FinancingPlan.MaxExtraPayments)
            throw new DomainException("Too many extra amortization events.", "too_many_extras");

        var extrasByInstallment = ResolveExtras(extras, request.TermMonths, request.FirstYear, request.FirstMonth);
        var hasExtras = extrasByInstallment.Count > 0;

        var schedule = BuildSchedule(
            request.Principal,
            request.TermMonths,
            request.MonthlyRate,
            request.InsurancePercentPerMonth,
            request.MonthlyFee,
            request.System,
            extrasByInstallment,
            request.FirstYear,
            request.FirstMonth,
            applyExtras: true);

        IReadOnlyList<AmortizationScheduleRowDto>? baseline = null;
        decimal? interestSaved = null;

        if (hasExtras)
        {
            baseline = BuildSchedule(
                request.Principal,
                request.TermMonths,
                request.MonthlyRate,
                request.InsurancePercentPerMonth,
                request.MonthlyFee,
                request.System,
                extrasByInstallment,
                request.FirstYear,
                request.FirstMonth,
                applyExtras: false);

            var baselineInterest = baseline.Sum(row => row.Interest);
            interestSaved = Money.Round(baselineInterest - schedule.Sum(row => row.Interest));
        }

        return new AmortizationScheduleResultDto(
            schedule,
            baseline,
            Money.Round(schedule.Sum(row => row.Interest)),
            Money.Round(schedule.Sum(row => row.Insurance)),
            Money.Round(schedule.Sum(row => row.Fee)),
            Money.Round(schedule.Sum(row => row.TotalInstallment)),
            interestSaved);
    }

    private IReadOnlyList<AmortizationScheduleRowDto> BuildSchedule(
        decimal principal,
        int termMonths,
        decimal monthlyRate,
        decimal insurancePercentPerMonth,
        decimal monthlyFee,
        AmortizationSystem system,
        IReadOnlyDictionary<int, (decimal Amount, ExtraAmortizationEffect Effect)> extrasByInstallment,
        int? firstYear,
        int? firstMonth,
        bool applyExtras)
    {
        var strategy = strategyFactory.Get(system);
        var rows = new List<AmortizationScheduleRowDto>(termMonths);
        var balance = Money.Round(principal);
        var fixedAmortization = system == AmortizationSystem.Sac
            ? strategy.ComputeBaseInstallment(principal, monthlyRate, termMonths)
            : 0m;
        var baseInstallment = system == AmortizationSystem.Price
            ? strategy.ComputeBaseInstallment(principal, monthlyRate, termMonths)
            : 0m;

        var plannedTerm = termMonths;
        var number = 0;

        while (balance > 0m && number < plannedTerm)
        {
            number++;
            var opening = balance;
            var interest = Money.Round(opening * monthlyRate);
            var insurance = Money.Round(opening * (insurancePercentPerMonth / 100m));
            var fee = Money.Round(monthlyFee);
            var remaining = plannedTerm - number + 1;

            var amortization = strategy.ComputeAmortization(
                opening,
                interest,
                baseInstallment,
                fixedAmortization,
                remaining);

            if (number == plannedTerm || amortization >= opening)
                amortization = opening;

            var extraAmount = 0m;
            ExtraAmortizationEffect? effect = null;

            if (applyExtras && extrasByInstallment.TryGetValue(number, out var extra))
            {
                if (extra.Amount > opening - amortization + 0.0000001m && extra.Amount > opening)
                    throw new DomainException("Extra amortization exceeds balance.", "extra_exceeds_balance");

                var maxExtra = Money.Round(opening - amortization);
                if (extra.Amount > maxExtra + 0.009m)
                    throw new DomainException("Extra amortization exceeds balance.", "extra_exceeds_balance");

                extraAmount = Money.Round(Math.Min(extra.Amount, maxExtra));
                effect = extra.Effect;
            }

            var principalReduction = Money.Round(amortization + extraAmount);
            if (principalReduction > opening)
            {
                extraAmount = Money.Round(opening - amortization);
                if (extraAmount < 0m)
                {
                    amortization = opening;
                    extraAmount = 0m;
                }

                principalReduction = opening;
            }

            balance = Money.Round(opening - principalReduction);
            if (balance < 0m)
                balance = 0m;

            if (number == plannedTerm && balance != 0m)
            {
                amortization = Money.Round(amortization + balance);
                principalReduction = Money.Round(amortization + extraAmount);
                balance = 0m;
            }

            var totalInstallment = Money.Round(amortization + interest + insurance + fee + extraAmount);
            var (year, month) = ResolveCompetence(firstYear, firstMonth, number);

            rows.Add(new AmortizationScheduleRowDto(
                number,
                year,
                month,
                amortization,
                interest,
                insurance,
                fee,
                extraAmount,
                totalInstallment,
                balance));

            if (balance == 0m)
                break;

            if (applyExtras && effect == ExtraAmortizationEffect.ReduceInstallment)
            {
                var remainingAfter = plannedTerm - number;
                if (remainingAfter > 0)
                {
                    if (system == AmortizationSystem.Price)
                        baseInstallment = strategy.ComputeBaseInstallment(balance, monthlyRate, remainingAfter);
                    else
                        fixedAmortization = Money.Round(balance / remainingAfter);
                }
            }
        }

        var amortizationSum = Money.Round(rows.Sum(row => row.Amortization + row.ExtraAmount));
        if (amortizationSum != Money.Round(principal) && rows.Count > 0)
        {
            var last = rows[^1];
            var delta = Money.Round(principal - amortizationSum);
            var adjustedAmortization = Money.Round(last.Amortization + delta);
            var adjustedTotal = Money.Round(adjustedAmortization + last.Interest + last.Insurance + last.Fee + last.ExtraAmount);
            rows[^1] = last with
            {
                Amortization = adjustedAmortization,
                TotalInstallment = adjustedTotal,
                ClosingBalance = 0m
            };
        }

        return rows;
    }

    private static IReadOnlyDictionary<int, (decimal Amount, ExtraAmortizationEffect Effect)> ResolveExtras(
        IReadOnlyList<FinancingExtraPaymentInputDto> extras,
        int termMonths,
        int? firstYear,
        int? firstMonth)
    {
        var map = new Dictionary<int, (decimal Amount, ExtraAmortizationEffect Effect)>();

        foreach (var extra in extras)
        {
            if (extra.Amount <= 0m)
                throw new DomainException("Extra amount must be positive.", "must_be_positive");

            if (!Enum.IsDefined(extra.Effect))
                throw new DomainException("Invalid extra amortization effect.", "invalid_extra_effect");

            var installment = ResolveInstallmentNumber(extra, termMonths, firstYear, firstMonth);
            if (installment < 1 || installment > termMonths)
                throw new DomainException("Extra amortization is outside the term.", "extra_outside_term");

            if (map.ContainsKey(installment))
            {
                var existing = map[installment];
                if (existing.Effect != extra.Effect)
                    throw new DomainException("Conflicting extra amortization effects.", "invalid_extra_effect");

                map[installment] = (Money.Round(existing.Amount + extra.Amount), extra.Effect);
            }
            else
            {
                map[installment] = (Money.Round(extra.Amount), extra.Effect);
            }
        }

        return map;
    }

    private static int ResolveInstallmentNumber(
        FinancingExtraPaymentInputDto extra,
        int termMonths,
        int? firstYear,
        int? firstMonth)
    {
        if (extra.OffsetMonths is not null)
            return extra.OffsetMonths.Value;

        if (extra.Year is null || extra.Month is null)
            throw new DomainException("Extra amortization timing is required.", "required");

        if (firstYear is null || firstMonth is null)
            throw new DomainException("First installment competence is required for dated extras.", "required");

        var offset = (extra.Year.Value - firstYear.Value) * 12 + (extra.Month.Value - firstMonth.Value);
        var installment = offset + 1;
        if (installment < 1 || installment > termMonths)
            throw new DomainException("Extra amortization is outside the term.", "extra_outside_term");

        return installment;
    }

    private static (int? Year, int? Month) ResolveCompetence(int? firstYear, int? firstMonth, int installmentNumber)
    {
        if (firstYear is null || firstMonth is null)
            return (null, null);

        var totalMonths = (firstYear.Value * 12 + (firstMonth.Value - 1)) + (installmentNumber - 1);
        var year = totalMonths / 12;
        var month = totalMonths % 12 + 1;
        return (year, month);
    }
}
