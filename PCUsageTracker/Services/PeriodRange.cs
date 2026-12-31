using System;

using PCUsageTracker.Models;

namespace PCUsageTracker.Services;

public static class PeriodRange
{
    public static (DateOnly From, DateOnly ToExclusive) Get(DateOnly day, Period period)
    {
        var from = period switch
        {
            Period.Day => day,
            Period.Week => day.AddDays(-(((int)day.DayOfWeek + 6) % 7)),
            Period.Month => new DateOnly(day.Year, day.Month, 1),
            _ => throw new ArgumentOutOfRangeException(nameof(period), period, null),
        };
        return (from, Move(from, period, 1));
    }

    public static DateOnly Move(DateOnly day, Period period, int steps)
    {
        switch (period)
        {
            case Period.Day:
                return day.AddDays(steps);
            case Period.Week:
                return day.AddDays(7 * steps);
            case Period.Month:
                return day.AddMonths(steps);
            default:
                throw new ArgumentOutOfRangeException(nameof(period), period, null);

        }
    }
}
