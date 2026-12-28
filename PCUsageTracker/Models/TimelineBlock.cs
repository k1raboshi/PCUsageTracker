using System;

namespace PCUsageTracker.Models;

public record TimelineBlock(string DisplayName, DateTime Start, DateTime End, int? ColorIndex);
