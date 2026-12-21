using System;

namespace PCUsageTracker.Models;

public record AppUsage(string ProcessName, TimeSpan Total);
