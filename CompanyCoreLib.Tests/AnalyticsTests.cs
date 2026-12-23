using CompanyCoreLib;

namespace CompanyCoreLib.Tests;

[TestClass]
public class AnalyticsTests
{
    private static Analytics analytics = null!;

    // Y - предыдущий календарный год
    private static readonly int Y = DateTime.Now.Year - 1;

    [ClassInitialize]
    public static void Init(TestContext context)
    {
        analytics = new Analytics();
    }

    private static DateTime D(int year, int month, int day = 1, int hour = 0, int minute = 0)
        => new DateTime(year, month, day, hour, minute, 0);

    // TC-01
    [TestMethod]
    public void PopularMonths_DifferentCounts_SortedByPopularity()
    {
        var dates = new List<DateTime>
        {
            D(Y, 12, 12, 14, 43), D(Y, 12, 1, 15, 5),
            D(Y, 11, 4, 9, 1), D(Y, 10, 15, 12)
        };
        var expected = new List<DateTime> { D(Y, 12), D(Y, 10), D(Y, 11) };

        var actual = analytics.PopularMonths(dates);

        CollectionAssert.AreEqual(expected, actual);
    }

    // TC-02
    [TestMethod]
    public void PopularMonths_SameCounts_EarlierFirst()
    {
        var dates = new List<DateTime>
        {
            D(Y, 12, 5, 10), D(Y, 12, 20, 12),
            D(Y, 11, 3, 14), D(Y, 11, 15, 16),
            D(Y, 10, 10, 9)
        };
        var expected = new List<DateTime> { D(Y, 11), D(Y, 12), D(Y, 10) };

        var actual = analytics.PopularMonths(dates);

        CollectionAssert.AreEqual(expected, actual);
    }

    // TC-03
    [TestMethod]
    public void PopularMonths_OtherYears_Ignored()
    {
        var dates = new List<DateTime>
        {
            D(Y, 9, 10, 10), D(Y, 9, 15, 12), D(Y, 10, 5, 14),
            D(Y + 1, 11, 10, 10), D(Y - 1, 12, 10, 10)
        };
        var expected = new List<DateTime> { D(Y, 9), D(Y, 10) };

        var actual = analytics.PopularMonths(dates);

        CollectionAssert.AreEqual(expected, actual);
    }

    // TC-04
    [TestMethod]
    public void PopularMonths_SameMonth_Grouped()
    {
        var dates = new List<DateTime>
        {
            D(Y, 6, 1, 8, 15), D(Y, 6, 10, 12, 30),
            D(Y, 6, 25, 18, 45), D(Y, 7, 5, 10)
        };
        var expected = new List<DateTime> { D(Y, 6), D(Y, 7) };

        var actual = analytics.PopularMonths(dates);

        CollectionAssert.AreEqual(expected, actual);
    }

    // TC-05
    [TestMethod]
    public void PopularMonths_EmptyList_EmptyResult()
    {
        var actual = analytics.PopularMonths(new List<DateTime>());

        Assert.AreEqual(0, actual.Count);
    }

    // TC-06
    [TestMethod]
    public void PopularMonths_NoPreviousYear_EmptyResult()
    {
        var dates = new List<DateTime>
        {
            D(Y + 1, 1, 10, 10), D(Y + 1, 2, 15, 12), D(Y - 1, 3, 20, 14)
        };

        var actual = analytics.PopularMonths(dates);

        Assert.AreEqual(0, actual.Count);
    }
}