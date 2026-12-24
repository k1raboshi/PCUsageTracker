using System;
using System.Collections.Generic;

namespace PCUsageTracker.Models;

public record DayUsage(DateOnly Day, IReadOnlyList<DaySegment> Segments);
