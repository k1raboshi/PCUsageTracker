using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using PCUsageTracker.Data;
using PCUsageTracker.Models;

namespace PCUsageTracker.Services;

public class UsageStats(IDbContextFactory<AppDbContext> dbFactory)
{
    private const double MainAppShare = 0.05;
    private static readonly TimeSpan MinMainAppTime = TimeSpan.FromMinutes(5);
    public List<AppUsage> GetUsage(DateOnly from, DateOnly toExclusive)
    {

        var dayStartUtc = ToUtc(from);
        var dayEndUtc = ToUtc(toExclusive);

        using var dbContext = dbFactory.CreateDbContext();
        var spans = SpansBetween(dbContext, dayStartUtc, dayEndUtc)
            .AsEnumerable();

        var usages = spans.GroupBy(s => s.App.ProcessName)
            .Select(g => new AppUsage(
                ProcessName: g.Key,
                DisplayName: g.First().App.DisplayName ?? g.Key,
                ColorIndex: g.First().App.ColorIndex,
                Category: CategoryOf(g.First().App),
                Total: SumUsage(g, dayStartUtc, dayEndUtc)))
            .OrderByDescending(s => s.Total)
            .ToList();

        var maxUsage = usages.Count > 0 ? usages[0].Total.Ticks : 0;
        var totalUsage = usages.Sum(x => x.Total.Ticks);
        var summaries = usages
            .Select(x =>
            {
                if (maxUsage > 0)
                {
                    var share = (double)x.Total.Ticks / maxUsage;
                    return x with { Share = share, IsMain = x.Total.Ticks > totalUsage * MainAppShare && x.Total > MinMainAppTime };
                }

                return x;
            })
            .ToList();

        var needColor = summaries
            .Where(u => u.IsMain && u.ColorIndex is null)
            .Select(u => u.ProcessName)
            .ToList();

        if (needColor.Count > 0)
            AssignColors(dbContext, needColor);

        return summaries;
    }

    public List<TimelineBlock> GetTimeline(DateOnly day, HashSet<string> mainApps)
    {
        var dayStartUtc = ToUtc(day);
        var dayEndUtc = ToUtc(day.AddDays(1));

        using var dbContext = dbFactory.CreateDbContext();
        var spans = SpansBetween(dbContext, dayStartUtc, dayEndUtc)
            .OrderBy(s => s.StartUtc)
            .AsEnumerable()
            .Select(s =>
            {
                var (start, end) = Clip(s, dayStartUtc, dayEndUtc);
                return new TimelineBlock(
                    DisplayName: NameOf(s.App),
                    Start: start.ToLocalTime(),
                    End: end.ToLocalTime(),
                    ColorIndex: mainApps.Contains(s.App.ProcessName) ? s.App.ColorIndex : null
                );
            })
            .ToList();

        return spans;
    }

    public List<DayUsage> GetDailyUsage(DateOnly from, DateOnly toExclusive, IReadOnlySet<string> mainApps)
    {
        var periodStartUtc = ToUtc(from);
        var periodEndUtc = ToUtc(toExclusive);

        using var dbContext = dbFactory.CreateDbContext();
        var spans = SpansBetween(dbContext, periodStartUtc, periodEndUtc)
            .ToList();

        var result = new List<DayUsage>();
        for (var day = from; day < toExclusive; day = day.AddDays(1))
        {
            var dayStartUtc = ToUtc(day);
            var dayEndUtc = ToUtc(day.AddDays(1));
            var segments = spans
                .Where(s => s.EndUtc > dayStartUtc && s.StartUtc < dayEndUtc)
                .GroupBy(s => mainApps.Contains(s.App.ProcessName) ? s.App.ProcessName : DaySegment.Other)
                .Select(g => new DaySegment(
                    Name: mainApps.Contains(g.Key) ? NameOf(g.First().App) : g.Key,
                    ColorIndex: mainApps.Contains(g.Key) ? g.First().App.ColorIndex : null,
                    Total: SumUsage(g, dayStartUtc, dayEndUtc)))
                .OrderByDescending(s => s.Name == DaySegment.Other)
                .ThenBy(s => s.Total)
                .ToList();
            result.Add(new DayUsage(day, segments));
        }
        return result;
    }

    public void SetHidden(string processName, bool isHidden)
    {
        using var db = dbFactory.CreateDbContext();
        db.Apps
            .Where(a => a.ProcessName == processName)
            .ExecuteUpdate(a => a.SetProperty(x => x.IsHidden, isHidden));
    }
    public void SetCategory(string processName, AppCategory? category)
    {
        using var db = dbFactory.CreateDbContext();
        db.Apps
            .Where(a => a.ProcessName == processName)
            .ExecuteUpdate(a => a.SetProperty(x => x.Category, category));
    }

    public List<HiddenApp> GetHiddenApps()
    {
        using var dbContext = dbFactory.CreateDbContext();
        return dbContext.Apps
            .AsNoTracking()
            .Where(a => a.IsHidden)
            .OrderBy(a => a.ProcessName)
            .Select(a => new HiddenApp(a.ProcessName, NameOf(a)))
            .ToList();
    }

    public TimeSpan GetTotal(DateOnly from, DateOnly toExclusive)
    {
        var dayStartUtc = ToUtc(from);
        var dayEndUtc = ToUtc(toExclusive);

        using var dbContext = dbFactory.CreateDbContext();
        var spans = SpansBetween(dbContext, dayStartUtc, dayEndUtc)
            .AsEnumerable();

        return SumUsage(spans, dayStartUtc, dayEndUtc);
    }

    public List<ExportRow> GetExportRows(DateOnly from, DateOnly toExclusive)
    {
        var fromUtc = ToUtc(from);
        var toExclusiveUtc = ToUtc(toExclusive);

        using var dbContext = dbFactory.CreateDbContext();
        var spans = SpansBetween(dbContext, fromUtc, toExclusiveUtc)
            .OrderBy(s => s.StartUtc)
            .AsEnumerable()
            .Select(s =>
            {
                var (start, end) = Clip(s, fromUtc, toExclusiveUtc);
                start = ToWholeSecond(start);
                end = ToWholeSecond(end);
                return new ExportRow(
                    App: NameOf(s.App),
                    Category: CategoryOf(s.App),
                    Start: start.ToLocalTime(),
                    End: end.ToLocalTime(),
                    Duration: end - start
                );
            })
            .Where(r => r.Duration > TimeSpan.Zero)
            .ToList();

        return spans;
    }

    private static (DateTime Start, DateTime End) Clip(UsageSpan s, DateTime from, DateTime to)
    {
        var start = s.StartUtc < from ? from : s.StartUtc;
        var end = s.EndUtc > to ? to : s.EndUtc;
        return (start, end);
    }

    private static TimeSpan UsagePart(UsageSpan s, DateTime from, DateTime to)
    {
        var (start, end) = Clip(s, from, to);
        return end - start;
    }

    private static void AssignColors(AppDbContext db, List<string> names)
    {
        int next = (db.Apps.Max(a => a.ColorIndex) ?? -1) + 1;

        foreach (var app in db.Apps.Where(a => names.Contains(a.ProcessName)).ToList())
            app.ColorIndex = next++;

        db.SaveChanges();
    }

    private static DateTime ToWholeSecond(DateTime t) => new(t.Ticks - t.Ticks % TimeSpan.TicksPerSecond, t.Kind);

    private static DateTime ToUtc(DateOnly day) => day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
    private static IQueryable<UsageSpan> SpansBetween(AppDbContext db, DateTime fromUtc, DateTime toUtc) =>
        db.UsageSpans.AsNoTracking().Include(s => s.App).Where(s => s.EndUtc > fromUtc && s.StartUtc < toUtc && !s.App.IsHidden);
    private static TimeSpan SumUsage(IEnumerable<UsageSpan> spans, DateTime fromUtc, DateTime toUtc) =>
        TimeSpan.FromTicks(spans.Sum(s => UsagePart(s, fromUtc, toUtc).Ticks));

    private static AppCategory? CategoryOf(TrackedApp app) => app.Category ?? KnownApps.Guess(app.ProcessName, app.ExePath);
    private static string NameOf(TrackedApp app) => app.DisplayName ?? app.ProcessName;
}
