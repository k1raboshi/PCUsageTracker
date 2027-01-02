using System;

using PCUsageTracker.Data;

namespace PCUsageTracker.Models;

public record ExportRow(string App, AppCategory? Category, DateTime Start, DateTime End, TimeSpan Duration);
