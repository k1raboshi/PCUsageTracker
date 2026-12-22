using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using PCUsageTracker.Data;
using PCUsageTracker.Models;

namespace PCUsageTracker.Services;

public class UsageStats(IDbContextFactory<AppDbContext> dbFactory)
{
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
        return usages;
    }

    private static TimeSpan UsagePart(UsageSpan s, DateTime from, DateTime to)
    {
        var start = s.StartUtc < from ? from : s.StartUtc;
        var end = s.EndUtc > to ? to : s.EndUtc;
        return end - start;
    }
}
