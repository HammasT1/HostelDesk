namespace HostelDesk.Business;

/// <summary>
/// Divides a bill into shares (Twist C). Equal, pro-rata and by-payer splits are the same sum with
/// different weights: 1 each, days stayed, or percentages.
/// </summary>
public static class SplitCalculator
{
    /// <summary>
    /// Share(i) = Total x Weight(i) / Sum of weights, rounded to whole rupees.
    /// The last share takes the rounding difference, so the shares always add up exactly (BR-02).
    /// </summary>
    public static decimal[] ByWeight(decimal total, IReadOnlyList<decimal> weights)
    {
        Rule.Money(total, "The bill total");
        Rule.Check(weights.Count > 0, "There is nobody to share this bill.");
        Rule.Check(weights.All(w => w > 0), "Every share needs a weight above zero.");

        var sum = weights.Sum();
        var shares = new decimal[weights.Count];
        for (var i = 0; i < shares.Length - 1; i++)
            shares[i] = Math.Round(total * weights[i] / sum, 0, MidpointRounding.AwayFromZero);
        shares[^1] = total - shares.Sum();

        Rule.Check(shares.All(s => s > 0), "This bill is too small to split between so many payers.");
        return shares;
    }

    public static decimal[] Equal(decimal total, int people) =>
        ByWeight(total, Enumerable.Repeat(1m, people).ToArray());

    public static decimal[] ByDays(decimal total, IReadOnlyList<int> days) =>
        ByWeight(total, days.Select(d => (decimal)d).ToArray());

    public static decimal[] ByPercent(decimal total, IReadOnlyList<decimal> percentages)
    {
        Rule.Check(percentages.Sum() == 100, "The percentages must add up to exactly 100.");
        return ByWeight(total, percentages);
    }

    /// <summary>Days of a stay that fall inside a period, counting the first and last day.</summary>
    public static int DaysStayed(DateTime from, DateTime? to, DateTime periodStart, DateTime periodEnd)
    {
        var start = from > periodStart ? from : periodStart;
        var end = to is { } left && left < periodEnd ? left : periodEnd;
        return Math.Max(0, (end.Date - start.Date).Days + 1);
    }
}
