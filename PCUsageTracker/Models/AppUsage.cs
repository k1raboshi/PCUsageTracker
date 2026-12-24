using System;

namespace PCUsageTracker.Models;

public record AppUsage(string ProcessName, TimeSpan Total, int? ColorIndex, double Share = 0, bool IsMain = false)
{
    public string TotalText => $"{(int)Total.TotalHours:D2}:{Total.Minutes:D2}:{Total.Seconds:D2}";
}
