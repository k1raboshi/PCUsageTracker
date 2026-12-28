using System;

using PCUsageTracker.Data;

namespace PCUsageTracker.Models;

public record CategoryUsage(AppCategory? Category, TimeSpan Total)
{
    public string Name => Category?.ToString() ?? "Uncategorized";
    public string TotalText => $"{(int)Total.TotalHours}:{Total.Minutes:D2}";
}
