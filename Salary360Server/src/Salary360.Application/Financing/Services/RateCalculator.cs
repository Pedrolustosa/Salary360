using Salary360.Application.Financing.Interfaces;
using Salary360.Domain.Enums;

namespace Salary360.Application.Financing.Services;

public sealed class RateCalculator : IRateCalculator
{
    private const int RatePlaces = 12;

    public decimal ToMonthlyRate(decimal ratePercent, RateKind kind)
    {
        if (kind == RateKind.Monthly)
            return RoundRate(ratePercent / 100m);

        var annual = (double)(ratePercent / 100m);
        var monthly = Math.Pow(1d + annual, 1d / 12d) - 1d;
        return RoundRate((decimal)monthly);
    }

    public decimal EstimateMonthlyIrr(decimal initialOutflow, IReadOnlyList<decimal> monthlyCashFlows)
    {
        if (initialOutflow <= 0m || monthlyCashFlows.Count == 0)
            return 0m;

        var pv = (double)initialOutflow;
        var flows = monthlyCashFlows.Select(x => (double)x).ToArray();

        var low = -0.999999d;
        var high = 10d;
        var npvLow = Npv(low, pv, flows);
        var npvHigh = Npv(high, pv, flows);

        if (double.IsNaN(npvLow) || double.IsNaN(npvHigh) || npvLow * npvHigh > 0d)
        {
            var guess = flows.Sum() > 0d ? flows.Average() / pv : 0.01d;
            return RoundRate((decimal)NewtonRaphson(pv, flows, Math.Clamp(guess, 0.0001d, 1d)));
        }

        for (var i = 0; i < 100; i++)
        {
            var mid = (low + high) / 2d;
            var npvMid = Npv(mid, pv, flows);
            if (Math.Abs(npvMid) < 1e-10d)
                return RoundRate((decimal)mid);

            if (npvLow * npvMid <= 0d)
            {
                high = mid;
                npvHigh = npvMid;
            }
            else
            {
                low = mid;
                npvLow = npvMid;
            }
        }

        return RoundRate((decimal)((low + high) / 2d));
    }

    public decimal AnnualizeMonthlyRate(decimal monthlyRate)
    {
        var annual = Power(1m + monthlyRate, 12) - 1m;
        return RoundRate(annual);
    }

    public decimal Power(decimal value, int exponent)
    {
        if (exponent == 0)
            return 1m;

        if (exponent < 0)
        {
            var positive = Power(value, -exponent);
            return positive == 0m ? 0m : 1m / positive;
        }

        var result = 1m;
        for (var i = 0; i < exponent; i++)
            result *= value;

        return result;
    }

    private static double NewtonRaphson(double pv, double[] flows, double guess)
    {
        var rate = guess;
        for (var i = 0; i < 50; i++)
        {
            double f = -pv;
            double df = 0d;
            for (var t = 1; t <= flows.Length; t++)
            {
                var denom = Math.Pow(1d + rate, t);
                f += flows[t - 1] / denom;
                df -= t * flows[t - 1] / (denom * (1d + rate));
            }

            if (Math.Abs(df) < 1e-14d)
                break;

            var next = rate - f / df;
            if (Math.Abs(next - rate) < 1e-12d)
                return next;

            rate = next;
        }

        return rate;
    }

    private static double Npv(double rate, double pv, double[] flows)
    {
        double value = -pv;
        for (var t = 1; t <= flows.Length; t++)
            value += flows[t - 1] / Math.Pow(1d + rate, t);
        return value;
    }

    private static decimal RoundRate(decimal value)
        => Math.Round(value, RatePlaces, MidpointRounding.ToEven);
}
