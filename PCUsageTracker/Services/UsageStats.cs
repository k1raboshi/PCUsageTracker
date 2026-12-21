using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.EntityFrameworkCore;

using PCUsageTracker.Data;
using PCUsageTracker.Models;

namespace PCUsageTracker.Services;

public class UsageStats(IDbContextFactory<AppDbContext> dbFactory)
{
    public List<AppUsage> GetToday()
    {

        var dayStartUtc = DateTime.Today.ToUniversalTime();
        var dayEndUtc = DateTime.Today.AddDays(1).ToUniversalTime();

        using var dbContext = dbFactory.CreateDbContext();
        var spans = dbContext.UsageSpans
            .AsNoTracking()
            .Where(s => s.EndUtc > dayStartUtc && s.StartUtc < dayEndUtc)
            .AsEnumerable();

        var todayUsages = spans.GroupBy(s => s.ProcessName)
            .Select(g => new AppUsage(
                ProcessName: g.Key,
                Total: TimeSpan.FromTicks(g.Sum(s => TodayPart(s, dayStartUtc, dayEndUtc).Ticks))
            ))
            .OrderByDescending(s => s.Total)
            .ToList();
        return todayUsages;
    }

    private static TimeSpan TodayPart(UsageSpan s, DateTime from, DateTime to)
    {
        var start = s.StartUtc < from ? from : s.StartUtc;
        var end = s.EndUtc > to ? to : s.EndUtc;
        return end - start;
    }
}
