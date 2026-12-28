using System;
using System.Collections.Generic;
using System.Linq;

using PCUsageTracker.Data;

namespace PCUsageTracker.Models;

public record AppUsage(
    string ProcessName,
    string DisplayName,
    TimeSpan Total,
    int? ColorIndex,
    AppCategory? Category,
    double Share = 0,
    bool IsMain = false)
{
    public string TotalText => $"{(int)Total.TotalHours:D2}:{Total.Minutes:D2}:{Total.Seconds:D2}";
    public string CategoryText => Category?.ToString() ?? "Uncategorized";
    public IEnumerable<CategoryChoice> CategoryChoices =>
    Enum.GetValues<AppCategory>()
        .Select(c => new CategoryChoice(ProcessName, c))
        .Append(new CategoryChoice(ProcessName, null));
}
