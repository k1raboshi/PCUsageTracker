using System;

namespace PCUsageTracker.Models;

public record DaySegment(string Name, int? ColorIndex, TimeSpan Total)
{
    public const string Other = "Other";
}
