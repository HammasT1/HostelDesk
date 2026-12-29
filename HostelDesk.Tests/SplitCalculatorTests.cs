namespace HostelDesk.Tests;

[TestClass]
public class SplitCalculatorTests
{
    [TestMethod]
    public void ProRata_Proposal_Example()   // Rs 6,000 for 30, 30 and 15 days
    {
        CollectionAssert.AreEqual(new[] { 2400m, 2400m, 1200m }, SplitCalculator.ByDays(6000, [30, 30, 15]));
    }

    [TestMethod]
    public void Rounding_Difference_Goes_To_Last_Share()
    {
        CollectionAssert.AreEqual(new[] { 333m, 333m, 334m }, SplitCalculator.Equal(1000, 3));
    }

    [TestMethod]
    public void Shares_Always_Add_Up_To_The_Total()   // BR-02
    {
        var random = new Random(7);
        for (var i = 0; i < 2000; i++)
        {
            var total = random.Next(1000, 5_000_000) / 100m;
            var days = Enumerable.Range(0, random.Next(1, 6)).Select(_ => random.Next(1, 32)).ToList();
            if (total < 200) continue;
            Assert.AreEqual(total, SplitCalculator.ByDays(total, days).Sum());
        }
    }

    [TestMethod]
    public void By_Payer_50_30_20()
    {
        CollectionAssert.AreEqual(new[] { 4500m, 2700m, 1800m }, SplitCalculator.ByPercent(9000, [50, 30, 20]));
    }

    [TestMethod]
    public void Percentages_Must_Add_Up_To_100() =>
        Assert.ThrowsException<BusinessException>(() => SplitCalculator.ByPercent(9000, [50, 30, 10]));

    [TestMethod]
    public void Bill_Too_Small_To_Split_Is_Refused() =>
        Assert.ThrowsException<BusinessException>(() => SplitCalculator.Equal(3, 5));

    [TestMethod]
    public void Days_Stayed_Counts_First_And_Last_Day()
    {
        DateTime start = new(2026, 11, 1), end = new(2026, 11, 30);
        Assert.AreEqual(30, SplitCalculator.DaysStayed(new(2026, 9, 1), null, start, end));
        Assert.AreEqual(15, SplitCalculator.DaysStayed(new(2026, 11, 16), null, start, end));
        Assert.AreEqual(10, SplitCalculator.DaysStayed(new(2026, 9, 1), new(2026, 11, 10), start, end));
        Assert.AreEqual(0, SplitCalculator.DaysStayed(new(2026, 12, 1), null, start, end));
    }
}
