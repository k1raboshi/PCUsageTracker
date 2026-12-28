using PCUsageTracker.Data;

namespace PCUsageTracker.Models;

public record CategoryChoice(string ProcessName, AppCategory? Category)
{
    public string Text => Category?.ToString() ?? "Automatic";
}
