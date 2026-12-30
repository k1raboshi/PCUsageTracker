using PCUsageTracker.Models;
using PCUsageTracker.Services;

namespace PCUsageTracker.Tests;

public sealed class UsageStatsTests : IDisposable
{
    private readonly TestDb _db = new();
    private readonly UsageStats _stats;

    public UsageStatsTests()
    {
        _stats = new UsageStats(_db);
        _db.AddApp("browser");
        _db.AddApp("work");
    }

    public void Dispose() => _db.Dispose();

    [Fact]
    public void Day_adds_up_spans_of_the_same_app()
    {
        _db.AddSpan("browser", "2026-12-30 10:00", "2026-12-30 11:00");
        _db.AddSpan("work", "2026-12-30 11:00", "2026-12-30 11:20");
        _db.AddSpan("browser", "2026-12-30 11:20", "2026-12-30 11:50");

        Assert.Equal(90, Minutes("browser", Period.Day, "2026-12-30"));
        Assert.Equal(20, Minutes("work", Period.Day, "2026-12-30"));
    }

    [Fact]
    public void Span_over_midnight_is_split_between_the_days()
    {
        _db.AddSpan("browser", "2026-12-30 23:30", "2026-12-31 01:00");

        Assert.Equal(30, Minutes("browser", Period.Day, "2026-12-30"));
        Assert.Equal(60, Minutes("browser", Period.Day, "2026-12-31"));
    }

    [Fact]
    public void Week_counts_only_monday_to_sunday()
    {
        _db.AddSpan("browser", "2026-12-27 23:00", "2026-12-28 00:10"); // Sunday to Monday: 10 inside
        _db.AddSpan("browser", "2026-12-30 12:00", "2026-12-30 12:20"); // Wednesday: 20 inside
        _db.AddSpan("browser", "2027-01-03 23:15", "2027-01-04 02:00"); // Sunday to Monday: 45 inside

        Assert.Equal(75, Minutes("browser", Period.Week, "2026-12-30"));
    }

    [Fact]
    public void Month_counts_only_its_own_days()
    {
        _db.AddSpan("browser", "2026-11-30 23:00", "2026-12-01 00:10"); // 10 inside
        _db.AddSpan("browser", "2026-12-15 12:00", "2026-12-15 12:20"); // 20 inside
        _db.AddSpan("browser", "2026-12-31 23:15", "2027-01-01 02:00"); // 45 inside

        Assert.Equal(75, Minutes("browser", Period.Month, "2026-12-15"));
    }

    [Fact]
    public void Hidden_app_is_not_counted()
    {
        _db.AddApp("secret", isHidden: true);
        _db.AddSpan("secret", "2026-12-30 10:00", "2026-12-30 11:00");

        Assert.Empty(Usage(Period.Day, "2026-12-30"));
    }

    [Fact]
    public void Daily_bars_add_up_to_the_week_total()
    {
        _db.AddSpan("browser", "2026-12-28 23:00", "2026-12-29 02:00");
        _db.AddSpan("work", "2026-12-29 02:00", "2026-12-29 02:30");
        _db.AddSpan("browser", "2027-01-03 23:00", "2027-01-04 01:00"); // 60 inside the week

        var (from, toExclusive) = PeriodRange.Get(new DateOnly(2026, 12, 30), Period.Week);
        var bars = _stats.GetDailyUsage(from, toExclusive, new HashSet<string> { "browser" });

        var barMinutes = bars.Select(d => d.Segments.Sum(s => s.Total.TotalMinutes));
        Assert.Equal([60, 150, 0, 0, 0, 0, 60], barMinutes);
        Assert.Equal(270, Usage(Period.Week, "2026-12-30").Sum(u => u.Total.TotalMinutes));
    }

    private List<AppUsage> Usage(Period period, string day)
    {
        var (from, toExclusive) = PeriodRange.Get(DateOnly.Parse(day), period);
        return _stats.GetUsage(from, toExclusive);
    }

    private double Minutes(string app, Period period, string day) =>
        Usage(period, day).Single(u => u.ProcessName == app).Total.TotalMinutes;
}
