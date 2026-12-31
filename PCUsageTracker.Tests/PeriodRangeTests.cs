using PCUsageTracker.Models;
using PCUsageTracker.Services;

namespace PCUsageTracker.Tests;

public class PeriodRangeTests
{
    [Theory]
    [InlineData(Period.Day, "2026-12-31", "2026-12-31", "2027-01-01")]
    [InlineData(Period.Week, "2026-12-28", "2026-12-28", "2027-01-04")] // Monday
    [InlineData(Period.Week, "2026-12-30", "2026-12-28", "2027-01-04")] // Wednesday
    [InlineData(Period.Week, "2027-01-03", "2026-12-28", "2027-01-04")] // Sunday, next year
    [InlineData(Period.Month, "2026-12-31", "2026-12-01", "2027-01-01")]
    [InlineData(Period.Month, "2028-02-29", "2028-02-01", "2028-03-01")] // leap year
    public void Get_returns_first_day_and_day_after_last(Period period, string day, string from, string toExclusive)
    {
        var range = PeriodRange.Get(DateOnly.Parse(day), period);

        Assert.Equal((DateOnly.Parse(from), DateOnly.Parse(toExclusive)), range);
    }

    [Theory]
    [InlineData("2026-12-31", Period.Day, 1, "2027-01-01")]
    [InlineData("2026-12-30", Period.Week, -1, "2026-12-23")]
    [InlineData("2026-12-31", Period.Month, -1, "2026-11-30")]
    public void Move_returns_correct_day(string day, Period period, int steps, string newDay)
    {
        var movedDay = PeriodRange.Move(DateOnly.Parse(day), period, steps);

        Assert.Equal(DateOnly.Parse(newDay), movedDay);
    }
}
