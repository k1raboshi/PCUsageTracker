using System;

namespace PCUsageTracker.Models;

public record AppUsage(string ProcessName, TimeSpan Total)
{
    public string TotalText => $"{(int)Total.TotalHours:D2}:{Total.Minutes:D2}:{Total.Seconds:D2}";
}
