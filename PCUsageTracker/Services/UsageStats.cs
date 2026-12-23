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
    public List<AppUsage> GetUsage(DateOnly from, DateOnly toExclusive)
    {

        var dayStartUtc = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
        var dayEndUtc = toExclusive.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();

        using var dbContext = dbFactory.CreateDbContext();
        var spans = dbContext.UsageSpans
            .AsNoTracking()
            .Where(s => s.EndUtc > dayStartUtc && s.StartUtc < dayEndUtc)
            .AsEnumerable();

        var usages = spans.GroupBy(s => s.ProcessName)
            .Select(g => new AppUsage(
                ProcessName: g.Key,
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
                    return x with { Share = share, IsMain = x.Total.Ticks > totalUsage * MainAppShare };
                }

                return x;
            })
            .ToList();
        return summaries;
    }

    public List<TimelineBlock> GetTimeline(DateOnly day, HashSet<string> mainApps)
    {
        var dayStartUtc = day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
        var dayEndUtc = day.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();

        using var dbContext = dbFactory.CreateDbContext();
        var spans = dbContext.UsageSpans
            .AsNoTracking()
            .Where(s => s.EndUtc > dayStartUtc && s.StartUtc < dayEndUtc)
            .OrderBy(s => s.StartUtc)
            .AsEnumerable()
            .Select(s =>
            {
                var (start, end) = Clip(s, dayStartUtc, dayEndUtc);
                return new TimelineBlock(
                    ProcessName: s.ProcessName,
                    Start: start.ToLocalTime(),
                    End: end.ToLocalTime(),
                    IsMain: mainApps.Contains(s.ProcessName)
                );
            }
            )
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
}
