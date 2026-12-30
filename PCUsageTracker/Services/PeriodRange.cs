using System;

using PCUsageTracker.Models;

namespace PCUsageTracker.Services;

public static class PeriodRange
{
    public static (DateOnly From, DateOnly ToExclusive) Get(DateOnly day, Period period)
    {
        switch (period)
        {
            case Period.Day:
                return (day, day.AddDays(1));
            case Period.Week:
                int daysBack = ((int)day.DayOfWeek + 6) % 7;
                var monday = day.AddDays(-daysBack);
                return (monday, monday.AddDays(7));
            case Period.Month:
                DateOnly firstDayMonth = new DateOnly(day.Year, day.Month, 1);
                return (firstDayMonth, firstDayMonth.AddMonths(1));
            default:
                throw new ArgumentOutOfRangeException(nameof(period), period, null);

        }
    }
}
