using System;
using System.Collections.Generic;
using System.Linq;

namespace CompanyCoreLib
{
    public class Analytics
    {
        public List<DateTime> PopularMonths(List<DateTime> dates)
        {
            int previousYear = DateTime.Now.Year - 1;

            Dictionary<DateTime, int> monthCounters =
                new Dictionary<DateTime, int>();

            foreach (DateTime date in dates)
            {
                if (date.Year == previousYear)
                {
                    DateTime monthStart =
                        new DateTime(date.Year, date.Month, 1, 0, 0, 0);

                    if (monthCounters.ContainsKey(monthStart))
                    {
                        monthCounters[monthStart]++;
                    }
                    else
                    {
                        monthCounters.Add(monthStart, 1);
                    }
                }
            }

            return monthCounters
                .OrderByDescending(item => item.Value)
                .ThenBy(item => item.Key)
                .Select(item => item.Key)
                .ToList();
        }
    }
}