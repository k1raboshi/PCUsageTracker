using System;

namespace PCUsageTracker.Models;

public record TimelineBlock(string ProcessName, DateTime Start, DateTime End, bool IsMain);
