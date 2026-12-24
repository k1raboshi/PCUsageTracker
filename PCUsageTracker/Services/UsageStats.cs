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

        var dayStartUtc = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
        var dayEndUtc = toExclusive.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();

        using var dbContext = dbFactory.CreateDbContext();
        var spans = dbContext.UsageSpans
            .AsNoTracking()
            .Include(s => s.App)
            .Where(s => s.EndUtc > dayStartUtc && s.StartUtc < dayEndUtc)
            .AsEnumerable();

        var usages = spans.GroupBy(s => s.App.ProcessName)
            .Select(g => new AppUsage(
                ProcessName: g.Key,
                ColorIndex: g.First().App.ColorIndex,
                Total: TimeSpan.FromTicks(g.Sum(s => UsagePart(s, dayStartUtc, dayEndUtc).Ticks))
            ))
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
        var dayStartUtc = day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
        var dayEndUtc = day.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();

        using var dbContext = dbFactory.CreateDbContext();
        var spans = dbContext.UsageSpans
            .AsNoTracking()
            .Include(s => s.App)
            .Where(s => s.EndUtc > dayStartUtc && s.StartUtc < dayEndUtc)
            .OrderBy(s => s.StartUtc)
            .AsEnumerable()
            .Select(s =>
            {
                var (start, end) = Clip(s, dayStartUtc, dayEndUtc);
                return new TimelineBlock(
                    ProcessName: s.App.ProcessName,
                    Start: start.ToLocalTime(),
                    End: end.ToLocalTime(),
                    ColorIndex: mainApps.Contains(s.App.ProcessName) ? s.App.ColorIndex : null
                );
            })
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
}
