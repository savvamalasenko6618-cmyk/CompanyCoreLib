using System;
using System.Collections.Generic;
using CompanyCoreLib;

class Program
{
    static void Main()
    {
        Analytics analytics = new Analytics();

        int year = DateTime.Now.Year - 1;

        List<DateTime> dates = new List<DateTime>
        {
            new DateTime(year, 12, 12, 14, 43, 0),
            new DateTime(year, 12, 1, 15, 5, 0),
            new DateTime(year, 11, 4, 9, 1, 0),
            new DateTime(year, 10, 15, 12, 0, 0),
            new DateTime(year, 11, 20, 10, 0, 0)
        };

        List<DateTime> result = analytics.PopularMonths(dates);

        foreach (DateTime date in result)
        {
            Console.WriteLine(date);
        }
    }
}
